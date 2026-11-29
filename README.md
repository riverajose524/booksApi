# Books API

An ASP.NET Core 10 Web API for managing books. It uses Entity Framework Core with MySQL, serves a small frontend from `wwwroot`, and includes Kubernetes manifests for running the API and database locally with kind.

## API endpoints

- `GET /api/books` — list books
- `GET /api/books/{id}` — get a book by ID
- `POST /api/books` — add a book
- `PUT /api/books/{id}` — update a book
- `DELETE /api/books/{id}` — delete a book

## Run with Docker Compose

Create a `.env` file in this directory. Use local development credentials and do not commit the file:

```dotenv
MYSQL_ROOT_PASSWORD=replace-with-a-local-root-password
MYSQL_USER=booksapp
MYSQL_PASSWORD=replace-with-a-local-password
```

Start the API and MySQL:

```powershell
docker compose up --build
```

Open <http://localhost:8080>. Compose publishes MySQL on port `3307` and stores its data in the `books_data` volume.

## Run on a local Kubernetes cluster with kind

Prerequisites: Docker Desktop using Linux containers, `kind`, `kubectl`, and the .NET 10 SDK with the `dotnet-ef` tool and EF Core Design package installed. On Windows with Docker Desktop's WSL 2 backend, the Docker runtime must use cgroup v2 for the Kubernetes node image used here.

Create a kind cluster if one does not already exist. This pins the cluster to a node image tested with this project setup:

```powershell
kind create cluster --name books --image kindest/node:v1.36.4@sha256:099e049362a1526b2db71494e1947aae99bd16290d7c895f2b7ea312e3cbfaed --wait 5m
kubectl config use-context kind-books
```

Create or update a Kubernetes Secret from the local `.env` file, then build and load the API image into kind:

```powershell
kubectl create secret generic books-db-secret --from-env-file=.env --dry-run=client -o yaml | kubectl apply -f -
docker build -t books-api:v2 .
kind load docker-image books-api:v2 --name books
```

Deploy MySQL and wait until it is ready:

```powershell
kubectl apply -f .\k8s\mysql.yaml
kubectl rollout status deployment/mysql --timeout=180s
kubectl wait --for=condition=Ready pod -l app=mysql --timeout=180s
```

The Kubernetes MySQL instance is separate from the Compose database. It stores data in the `mysql-data` persistent volume claim. Apply the EF Core migration to this database before deploying the API.

In one PowerShell window, forward a local port to MySQL and leave it running:

```powershell
kubectl port-forward service/db 3308:3306
```

In a second PowerShell window opened in this project directory, load the credentials from `.env`, temporarily override the EF connection string, and apply the migration:

```powershell
$credentials = @{}
Get-Content .env | ForEach-Object {
    if ($_ -match '^\s*([^#=]+)=(.*)$') {
        $credentials[$matches[1].Trim()] = $matches[2].Trim()
    }
}

$env:ConnectionStrings__BooksDatabase = "Server=127.0.0.1;Port=3308;Database=booksapi;User=$($credentials['MYSQL_USER']);Password=$($credentials['MYSQL_PASSWORD']);"
dotnet ef database update
Remove-Item Env:ConnectionStrings__BooksDatabase
```

Stop the MySQL port-forward with `Ctrl+C` after the migration finishes. Deploy the API:

```powershell
kubectl apply -f .\k8s\books-api.yaml
kubectl rollout status deployment/books-api --timeout=120s
kubectl get pods,svc,pvc
```

Forward the API Service to your computer and leave this command running:

```powershell
kubectl port-forward service/books-api 8081:8080
```

Open <http://localhost:8081>. The frontend is served by the API container and calls `/api/books` on the same host.

## Useful Kubernetes commands

```powershell
kubectl get pods,svc,pvc
kubectl logs deployment/books-api
kubectl logs deployment/mysql
```

Deleting the kind cluster with `kind delete cluster --name books` also deletes the cluster's MySQL data. The `.env` file is ignored by Git; keep passwords out of source control.

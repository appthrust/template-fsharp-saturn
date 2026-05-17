# F# Saturn API Template

Minimal F# API using Saturn on ASP.NET Core.

## Local development

```bash
dotnet run
```

## Docker

```bash
docker build -t template-fsharp-saturn .
docker run --rm -p 8080:8080 template-fsharp-saturn
```

Health check:

```bash
curl http://localhost:8080/healthz
```

open System
open Giraffe
open Saturn

let status =
    {|
        service = "fsharp-saturn"
        databaseConfigured = not (String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("DATABASE_URL")))
    |}

let appRouter =
    router {
        get "/" (json status)
        get "/healthz" (json status)
    }

let app =
    application {
        use_router appRouter
    }

run app

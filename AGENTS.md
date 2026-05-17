# Template Notes

This is an AppThrust template repository for an F# Saturn API.

Keep the container contract stable:

- listen on `PORT`/`ASPNETCORE_URLS` compatible port `8080`
- keep `/healthz` available for platform checks
- keep `DATABASE_URL` optional at startup

# Umbraco + GitHub Actions + Octopus Deploy demo

Umbraco 17 site (with The Starter Kit), built by GitHub Actions and deployed by Octopus Deploy.

```
git push ─► GitHub Actions (self-hosted runner)
              build ► package zip ► push to Octopus ► create release ► deploy to Development
                                                                            │
                                                Octopus UI: promote ► Production
```

| Environment | URL                     |
|-------------|-------------------------|
| Development | http://localhost:5001   |
| Production  | http://localhost:5002   |

`/deploy-info` on either site shows which environment and release is running.

## How the deployment works
- Octopus deploys the zip to a Linux SSH target (`octodeploy@WSL:2222`).
- A post-deploy script runs the site in a `mcr.microsoft.com/dotnet/aspnet:10.0` container,
  one per environment, with the SQLite database and media kept in Docker volumes.
- Umbraco installs itself unattended on first start; the admin login comes from
  Octopus sensitive variables.

## GitHub settings
- Variable `OCTOPUS_URL` = `http://localhost:8080`
- Secret `OCTOPUS_API_KEY` = an Octopus API key
- A self-hosted runner with the label `octopus-demo`

# GitHub Secrets Required for Workload Identity Federation

Configure these repository secrets before enabling CD:

- `GCP_WORKLOAD_IDENTITY_PROVIDER`: Full provider resource name, for example:
  `projects/123456789/locations/global/workloadIdentityPools/github/providers/github-oidc`
- `GCP_SERVICE_ACCOUNT`: Service account email used by GitHub Actions deploy job.
- `GCP_PROJECT_ID`: Google Cloud project ID hosting Artifact Registry and Cloud Run.

These secrets are referenced by `src/.github/workflows/cd.yml` and are required for OIDC auth.

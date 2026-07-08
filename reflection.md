# What I Would Improve With More Time

## Architecture Improvements

1. **Resilience patterns**: Add Polly-based retry/circuit-breaker policies around provider calls. In production, providers would be HTTP services that can fail or timeout.

2. **Caching layer**: Implement `IMemoryCache` or distributed cache for flight status results. Flight data doesn't change every second, so a 30-60 second cache would reduce provider load.

3. **Provider health checks**: Add ASP.NET Core health check endpoints for each provider. Support agents need visibility into which providers are degraded.

4. **Structured logging**: Add Serilog with structured log events for each provider query, merge decision, and API request. Enables operational dashboards.

## Code Quality

5. **FluentValidation**: Replace inline query parameter validation with a proper validation pipeline. Enables consistent error response formatting and reuse.

6. **API versioning**: Add `/api/v1/flights/status` versioning from the start. Avoids breaking changes when the contract evolves.

7. **OpenAPI/Swagger**: Add Swashbuckle for auto-generated API documentation. Makes the API self-describing for frontend developers.

8. **Configuration-driven providers**: Move provider vocabulary mappings to configuration (appsettings.json). Allows adding/modifying status mappings without code changes.

## Testing

9. **Contract tests**: Add tests that verify the provider response shape hasn't drifted. When real providers replace stubs, these become integration contract tests.

10. **Load testing**: Add k6 or NBomber scripts to verify the API handles concurrent requests. `Task.WhenAll` should scale, but it needs proof.

11. **Frontend tests**: Add Playwright or Cypress end-to-end tests covering the UI states (success, error, unknown, loading).

12. **Mutation testing**: Use Stryker.NET to verify test quality beyond line coverage. Current tests might have weak assertions that pass even with mutations.

## Frontend

13. **Accessibility**: Add ARIA labels, keyboard navigation, and screen reader announcements for status changes. Support agents may use assistive technologies.

14. **Loading skeleton**: Replace "Searching..." text with a skeleton UI that mirrors the result card layout. Reduces perceived latency.

15. **Auto-suggest flight numbers**: Add a datalist or autocomplete for known flight numbers. Reduces input errors for support agents.

16. **Responsive error handling**: Differentiate between network errors (service down) and validation errors (bad input). Show appropriate recovery actions for each.

## DevOps

17. **Dockerfile**: Add multi-stage Dockerfile for containerised deployment. Currently relies on .NET SDK being installed.

18. **CI/CD pipeline**: Add GitHub Actions workflow for build, test, and artifact publishing on push.

19. **Environment-based configuration**: Support multiple environments (dev, staging, prod) with different provider implementations swapped via DI configuration.

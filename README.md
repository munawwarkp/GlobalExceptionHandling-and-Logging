# ASP.NET Core Global Exception Handling & Logging

Production-ready global exception handling and structured logging setup for ASP.NET Core APIs.

## Features

- Centralized Exception Handling Middleware
- RFC7807 ProblemDetails Responses
- Structured Logging with Serilog
- Request/Response Logging
- Log File Storage
- TraceId Support
- Clean JSON Error Responses

## Tech Stack

- ASP.NET Core 10
- Serilog
- ProblemDetails

## Example Error Response

```json
{
  "title": "Internal Server Error",
  "status": 500,
  "detail": "An unexpected error occurred.",
  "traceId": "00-abc123"
}

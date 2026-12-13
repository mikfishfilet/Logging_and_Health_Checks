# OpsDemo

## Project Overview

OpsDemo is a simple ASP.NET Core application that demonstrates operational monitoring and logging. It uses console logging and custom middleware to record HTTP request paths, response status codes, and timestamps in a text file.

## Features

- Console logging
- File logging using custom middleware
- Automatic creation of the logs directory
- Health check endpoint
- Application version information
- Current UTC timestamp
- Available disk space information

## Health Endpoint

The `/health` endpoint returns JSON containing the application's health status, version, current UTC timestamp, and available disk space.

## Photographs
<img width="276" height="126" alt="image" src="https://github.com/user-attachments/assets/ae5774ef-7c07-403b-8e66-551b3528a554" />

<img width="549" height="121" alt="image" src="https://github.com/user-attachments/assets/a652c71e-1b0d-4b96-8c09-2c7b146dc770" />

## How to Run

1. Clone the repository.
2. Open the project folder in Visual Studio 2022.
3. Run the following command:

```bash
dotnet run
```

4. Open the application URL displayed in the terminal.
5. Visit `/health` to view the health information.
6. Check `logs/app.log` to view recorded requests.

## What I Learned

This project helped me understand how middleware can monitor incoming requests and record response information. I also learned how to configure console logging, write log entries to a text file, and create a health endpoint that provides useful application information such as its version, current UTC time, and available disk space.

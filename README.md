# QueueGo
### Know the Queue Before You Go

QueueGo is a queue management platform designed to reduce waiting time and improve the customer experience by allowing customers to explore businesses, check estimated waiting times, and join queues before arriving.

The platform also helps businesses manage their services, branches, and customer queues efficiently.

## Problem Statement

Customers often waste valuable time waiting in long queues without knowing how many people are ahead of them or how long they will have to wait.

Traditional queue systems lack transparency and make the waiting experience inconvenient for both customers and businesses.

## Our Solution

QueueGo provides a digital solution that connects customers with businesses through a simple and efficient queue management system.

Customers can:
- Discover available businesses and services.
- View estimated waiting times.
- Join a queue without unnecessary physical waiting.
- Track their queue position.

Businesses can:
- Manage their branches and services.
- Organize and manage customer queues.
- Manage tickets and customer interactions.
- Monitor their queue operations.

## Key Features

- **Business Discovery:** Browse available businesses and their services.
- **Queue Management:** Join and manage queues digitally.
- **Waiting Time Estimation:** Check estimated waiting times.
- **Ticket Tracking:** Follow your position in the queue.
- **Business Management:** Manage branches, services, and queue operations.

## Technology Stack

- **Backend:** C#, ASP.NET Core (.NET 8)
- **Database:** Microsoft SQL Server
- **ORM:** Entity Framework Core
- **Architecture:** ASP.NET Core MVC

## Project Structure

The project is organized to keep the application code clear and maintainable.

```text
QueueGo/
├── Controllers/
├── Models/
├── Views/
├── Data/
├── wwwroot/
├── Program.cs
└── appsettings.json
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Microsoft SQL Server
- Visual Studio 2022 or a compatible IDE

### Installation

1. Clone the repository:

```bash
git clone https://github.com/AhmedMahranDev/QueueGo.git
```

2. Navigate to the project directory:

```bash
cd QueueGo
```

3. Configure your database connection string in `appsettings.json`.

4. Apply database migrations:

```bash
dotnet ef database update
```

5. Run the application:

```bash
dotnet run
```

## Project Team

Developed as a team project under the Digital Egypt Pioneers Initiative (DEPI).

## Project Status

Currently under development.

---

**QueueGo – Know the Queue Before You Go.**

WebApiPractices

This repository contains multiple ASP.NET Core Web API practice projects that demonstrate real-world concepts such as CRUD operations, authentication, JWT authorization, API consumption, and versioning.

📂 Projects Overview
1. NZWalks.Api
A Web API that manages walks and regions in New Zealand.
Implements CRUD operations for Walks and Regions.
Demonstrates Entity Framework Core with repository pattern.
Provides APIs for storing and retrieving walk details.

Steps to Run in Visual Studio:

Open the solution in Visual Studio.
Right-click NZWalks.Api → Set as Startup Project.
Press F5 or click the Run button.
Swagger UI will be available at:
https://localhost:<port>/swagger

2. NZWalks.UI (Consumer MVC Application)

An MVC client application that consumes NZWalks.Api.
Calls NZWalks.Api endpoints to perform CRUD operations on Walks and Regions.
Demonstrates how to consume Web APIs in MVC using HttpClient.

Steps to Run in Visual Studio:

Start NZWalks.Api first (follow steps above).
Then right-click NZWalks.UI → Set as Startup Project.
Press F5.
Access the UI at:
https://localhost:<port>/

3. University.Api

A Web API to manage Courses, Students, and Enrollments.
One-to-Many Relationship:
One Course → Many Students
One Student → One Course
Implements JWT Authentication & Authorization.
Users must Register → Login → receive a JWT token.
Only authorized users can access resources.
Supports two roles:
Reader → Can only view data
Writer → Can perform CRUD operations

Steps to Run in Visual Studio:

Right-click University.Api → Set as Startup Project.
Press F5.
Use Swagger UI to test endpoints:
Register a user at /api/auth/register.
Login at /api/auth/login to obtain a JWT token.
Add the token in Swagger’s Authorize button or via request header:
Authorization: Bearer <your-token>

4. WebVersioning.Api

A demo project to showcase API Versioning in ASP.NET Core.
Demonstrates URL-based versioning.
Example:
api/v1/products
api/v2/products

Steps to Run in Visual Studio:

Right-click WebVersioning.Api → Set as Startup Project.
Press F5.
Test versioned endpoints using different URL versions.

🛠️ Prerequisites

Visual Studio 2022 or later
 with ASP.NET and web development workload installed

SQL Server / SQLite

🤝 Contributing

Pull requests are welcome!

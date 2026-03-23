# API Automation Testing Project (C#)

## Description
This project is a simple API automation test suite built using C#, RestSharp, and NUnit.

It tests a public REST API and covers the basic CRUD operations:
- GET
- POST
- PUT
- DELETE

The project is structured in a clean way using separate folders for clients, models, and tests.

## Tech Stack
- C#
- NUnit
- RestSharp

## Project Structure
ApiTests/
- Clients/JsonPlaceholderClient.cs
- Models/PostModel.cs
- Tests/PostApiTests.cs

## Test Scenarios
- Get a single post
- Create a new post
- Update an existing post
- Delete a post

## How to Run
1. Open the project in Visual Studio
2. Restore NuGet packages
3. Build the solution
4. Open Test Explorer
5. Run all tests

## API Used
This project uses JSONPlaceholder for API automation practice:
https://jsonplaceholder.typicode.com/

## Notes
This project was built to demonstrate API testing fundamentals, clean structure, and basic automation testing skills using C#.
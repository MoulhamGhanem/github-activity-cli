# GitHub User Activity CLI

A simple and efficient command-line interface (CLI) application built with C# and .NET. This tool fetches and displays the recent public activity of any GitHub user directly in the terminal.

## 🚀 Features

* **Real-time Data:** Fetches live events using the official GitHub REST API.
* **Smart Parsing:** Utilizes `System.Text.Json` with custom Data Models for clean, selective JSON deserialization.
* **Human-Readable Output:** Translates raw API event types (PushEvent, IssuesEvent, etc.) into formatted, user-friendly sentences.
* **Robust Error Handling:** Gracefully handles invalid usernames, empty activities, and network issues.

## 🛠️ Technologies Used

* C# / .NET 
* `HttpClient` for REST API communication
* Object-Oriented Programming (OOP) & Clean Architecture principles
* Git for version control (Atomic Commits)

## 💻 How to Use

1. Make sure you have the [.NET SDK](https://dotnet.microsoft.com/download) installed on your machine.
2. Clone this repository and navigate to the project folder.
3. Run the application from your terminal by passing a GitHub username as an argument:

```bash
dotnet run <username>
```

**Example:**
```bash
dotnet run MoulhamGhanem
```



## 🧠 What I Learned

Building this project helped me solidify my understanding of asynchronous programming in C#, handling complex nested JSON objects, avoiding `NullReferenceException` using defensive programming, and mapping API responses to strongly typed C# models.
```
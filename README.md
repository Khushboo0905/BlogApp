# Blog Content Management System

A web-based **Blog Content Management System** developed as an MCA academic project using ASP.NET Core MVC, C#, Entity Framework Core, and SQL Server.
The application allows administrators and authors to create, manage, edit, and publish blog posts. It also provides user authentication, role-based authorization, image uploads, rich text editing, comments, likes, newsletter subscriptions, and scheduled publishing.
The project aims to provide a simple and user-friendly platform for managing and publishing digital content.

## Features

- **User Authentication:** User registration, login, and logout using ASP.NET Core Identity.
- **Role-Based Authorization:** Access control based on assigned user roles.
- **Blog Management:** Create, edit, preview, publish, and delete blog posts.
- **Rich Text Editor:** Froala Editor integration for writing and formatting blog content.
- **Image Upload:** Cloudinary integration for cloud-based image storage.
- **Tag Management:** Organize blog posts using tags.
- **Search Functionality:** Search for blog posts and other records.
- **Sorting:** Sort records based on selected columns.
- **Pagination:** Display records across multiple pages.
- **Comments:** Allow readers to interact with published blog posts.
- **Likes:** Allow readers to like blog posts.
- **Newsletter Subscription:** Manage newsletter subscribers.
- **Scheduled Publishing:** Schedule blog posts for future publication.
- **Responsive Design:** Bootstrap-based interface for different screen sizes.

---

## Technologies Used

| Category | Technology |
|---|---|
| Programming Language | C# |
| Backend Framework | ASP.NET Core MVC (.NET 11) |
| Frontend | HTML, CSS, JavaScript |
| UI Framework | Bootstrap |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Rich Text Editor | Froala Editor |
| Image Storage | Cloudinary |
| Architecture | MVC Architecture |
| Design Pattern | Repository Pattern |
| Version Control | Git and GitHub |

---

## Project Structure

```text
Blog/
│
├── Blog.Web/
│   │
│   ├── Controllers/
│   │
│   ├── Models/
│   │   ├── Domain/
│   │   └── ViewModels/
│   │
│   ├── Repositories/
│   │
│   ├── Helpers/
│   │
│   ├── Views/
│   │
│   ├── wwwroot/
│   │
│   ├── appsettings.json
│   │
│   └── Program.cs
│
├── Screenshots/
│
└── README.md
```

---
## Getting Started

Follow these instructions to set up and run the project locally.

### Prerequisites

Install the following software:

- .NET 11 SDK
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio or Visual Studio Code
- Git

### 1. Clone the Repository

Open your terminal and execute:

```bash
git clone YOUR_GITHUB_REPOSITORY_URL
```

Navigate to the project directory:

```bash
cd Blog
```

### 2. Configure the Database

Open the `appsettings.json` file or configure the connection string using .NET User Secrets.

Example connection string:

```json
{
  "ConnectionStrings": {
    "BlogDbConnectionString": "Server=YOUR_SERVER;Database=BlogDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER` with your SQL Server instance name.
Make sure the connection string key matches the one configured in your application.

### 3. Configure Cloudinary

This project uses **Cloudinary** for cloud-based image storage.

Follow these steps to configure Cloudinary:

**Step 1:** Create an account at [Cloudinary](https://cloudinary.com/).
**Step 2:** Open the Cloudinary Dashboard.
**Step 3:** Obtain the following credentials:

- Cloud Name
- API Key
- API Secret

**Step 4:** Configure the credentials using .NET User Secrets.

Navigate to the `Blog.Web` project directory and execute:

```bash
dotnet user-secrets init
```

Add your Cloudinary credentials:

```bash
dotnet user-secrets set "CloudinarySettings:CloudName" "YOUR_CLOUD_NAME"

dotnet user-secrets set "CloudinarySettings:ApiKey" "YOUR_API_KEY"

dotnet user-secrets set "CloudinarySettings:ApiSecret" "YOUR_API_SECRET"
```

Replace the placeholder values with your actual Cloudinary credentials.

**Important:** The configuration keys must match your application's Cloudinary settings. Never commit API secrets or private credentials to GitHub.

Cloudinary Documentation: https://cloudinary.com/documentation

### 4. Configure Froala Editor
This project integrates **Froala Editor** as a rich text editor for creating and formatting blog content.
Follow these steps:
**Step 1:** Visit the official Froala website:
https://froala.com/wysiwyg-editor/
**Step 2:** Obtain the appropriate trial or commercial license according to your intended usage.
**Step 3:** Include Froala CSS and JavaScript files in your application.
Example CDN integration:

```html
<link
    href="https://cdn.jsdelivr.net/npm/froala-editor@latest/css/froala_editor.pkgd.min.css"
    rel="stylesheet"
    type="text/css"
/>

<script
    src="https://cdn.jsdelivr.net/npm/froala-editor@latest/js/froala_editor.pkgd.min.js">
</script>
```

**Step 4:** Initialize Froala Editor on the content textarea:

```javascript
new FroalaEditor('#Content');
```

Ensure the selector matches the ID of your content textarea.

**License Information:**

Froala Editor is a third-party rich text editor. This project uses its trial version for academic demonstration purposes. Production usage is subject to Froala's licensing terms.

Official Documentation: https://froala.com/wysiwyg-editor/docs/

> If your project already includes Froala through local files or another CDN, retain your existing configuration instead of adding the example scripts again.

### 5. Apply Database Migrations

Open a terminal in the `Blog.Web` project directory.

Execute:

```bash
dotnet ef database update
```

This applies the existing Entity Framework Core migrations and creates or updates the database schema.
If Entity Framework Core tools are not installed:

```bash
dotnet tool install --global dotnet-ef
```

If migrations are not included in the repository, create the required migration before updating the database.

### 6. Restore Dependencies
Execute:

```bash
dotnet restore
```
This restores the required NuGet packages.

### 7. Build the Project
Execute:

```bash
dotnet build
```
This checks the project for compilation errors.

### 8. Run the Application
Execute:
```bash
dotnet run
```

Open the local URL displayed in your terminal to access the application.
---

## Security and Configuration Notes

- Do not upload database passwords or private credentials to GitHub.
- Keep Cloudinary API credentials in User Secrets or environment variables.
- Do not commit private configuration files.
- Configure Froala according to its licensing requirements.
- Use role-based authorization to protect administrative functionality.
- Keep sensitive configuration outside source control.

---

## Future Enhancements

- Improved accessibility and reading experience.
- Additional blog analytics and reporting.
- Enhanced search and filtering.
- Additional notification functionality.
- More content customization options.

---

## Learning Outcomes

Through this project, I gained practical experience in:

- Developing web applications using ASP.NET Core MVC.
- Implementing CRUD operations.
- Working with Entity Framework Core and SQL Server.
- Implementing authentication and role-based authorization.
- Applying the Repository Pattern.
- Integrating third-party services such as Cloudinary and Froala.
- Working with frontend technologies and Bootstrap.
- Managing source code using Git and GitHub.

---

## Author
**MCA Academic Project**
**Project:** Blog Content Management System
**Technologies:** C# | ASP.NET Core MVC | .NET 11 | SQL Server | Entity Framework Core | Bootstrap | Cloudinary | Froala Editor
---

*Developed as part of my Master of Computer Applications (MCA) academic project.*

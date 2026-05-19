# AthexPix MVC Implementation & Run Guide

Congratulations! Your beautiful frontend wallpaper website has been converted into a premium, beginner-friendly **ASP.NET Core MVC** application. 

This guide contains the step-by-step instructions to set up the directories, migrate your existing media assets (images/video), and run the project locally on your Windows machine.

---

## 🏗️ Project Architecture & Design Highlights

We preserved **100% of your premium design and user experience**, but migrated it from a static webpage to a fully dynamic web application using a modern and elegant architecture:

1. **Modern Database Engine (SQLite + EF Core)**: The app runs on SQLite, which requires zero installation or database setup. Database creation and seeding are executed automatically at startup.
2. **Cohesive Premium UI Theme**: The newly added Login, Sign Up, Admin Dashboard, and Category management views fully leverage your original visual identity (glassmorphism cards, purple/cyan gradients, Outfit font, and dynamic micro-animations).
3. **Dynamic Category Filtering & Search**: The home gallery renders dynamically from the database using a high-fidelity dynamic JavaScript interface.
4. **Disk-backed Local Storage**: Wallpapers uploaded via the admin console are saved locally in the `wwwroot/uploads/` directory, and their virtual routing paths are safely stored in the database.
5. **Cookie-Based Sessions**: Standard cookie-based authentication is fully configured with authorized roles, keeping the administrative panel completely secure.

---

## 🚀 Setup & Execution Guide (For Cloned Repositories)

Follow these simple steps to run the application locally on your machine after cloning this repository:

### 📋 Prerequisites
Ensure you have the following installed on your system:
* **.NET 8.0 SDK** (Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/8.0))
* A terminal (PowerShell, Command Prompt, or bash)
* *Optional*: An IDE like Visual Studio 2022, VS Code, or JetBrains Rider.

---

### 💻 Step-by-Step Launch Instructions

#### Step 1: Open Terminal & Navigate to the Project Folder
Open your terminal and navigate to the directory containing the project file (`AthexPix.csproj`):
```bash
cd Athex-pix/AthexPix
```

#### Step 2: Restore Dependencies
Restore NuGet packages required by the application:
```bash
dotnet restore
```

#### Step 3: Run the Application
Start the development server:
```bash
dotnet run
```

---

### 🗄️ Database Auto-Initialization
When you run the application for the first time:
1. The app will automatically create a local SQLite database named `athexpix.db` inside your `AthexPix/` folder.
2. The database will automatically seed with default wallpaper categories (`Linux`, `Nature`, `Anime`, `Cars`, `Minimal`, `Space`).
3. 10 preset high-definition wallpapers (already stored in `wwwroot/uploads/`) will be populated in the gallery automatically.
4. The secure **Admin accounts** will be pre-configured and ready to use.

---

### 🌐 Accessing the Application
Once the terminal displays that the application has started, open your web browser and navigate to:
* **`https://localhost:5001`** (Secure HTTPS)
* *Or* **`http://localhost:5000`** (HTTP)

---

## 🔐 Administrative Account Details

The database is seeded with two secure default Admin accounts which you can use to demo the internship requirements:

* **👑 Primary Admin:**
  * **Username**: `Athex`
  * **Password**: `Athexdev`
* **👥 Secondary Admin:**
  * **Username**: `rohan`
  * **Password**: `Rohan@123`

To test standard registration, you can click **Sign Up** on the navbar to register standard users, who will automatically be logged in with the default `User` role.

---

## 🛠️ Admin Panel Actions
Logging in as any Admin account unlocks the **Admin Panel** link in the navigation bar. In the dashboard, you can:
* **Upload new wallpapers**: Enter a title, choose standard resolutions (HD/4K/8K), pick a category, and drag-and-drop or browse an image file to upload. It will immediately show an interactive preview on the screen!
* **Edit wallpapers**: Change the title, resolution, category, or upload an optional replacement image.
* **Delete wallpapers**: Deleting a wallpaper will safely remove it from the database and automatically delete its uploaded image file from your computer's storage space (`wwwroot/uploads/`) to save space.
* **Manage Categories**: Add custom categories to the system. The navbar's filters will automatically update! If you delete a category, the system warns you that it will cascade-delete wallpapers in that category.

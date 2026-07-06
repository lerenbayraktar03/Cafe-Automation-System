# ☕ Cafe Automation System

A desktop-based Cafe Automation and Inventory Management System
developed with **C#**, **Windows Forms**, and **Microsoft SQL Server**
as a graduation project.

## 📌 Project Overview

Cafe Automation System is a desktop application designed to simplify
daily cafe operations by providing role-based management for
administrators, staff, and cashiers.

The system manages products, ingredients, recipes, sales, inventory
tracking, and reporting while automatically updating ingredient stocks
after each completed sale.

------------------------------------------------------------------------

## ✨ Features

### 🔐 Authentication

-   Secure login system
-   Role-based authorization
-   Admin, Staff and Cashier accounts

### 👨‍💼 Admin Panel

-   User Management
-   Product Management
-   Ingredient Management
-   Recipe Management
-   Sales Monitoring
-   Stock Tracking
-   Reporting

### 👨‍🍳 Staff Panel

-   Create customer orders
-   Send orders to cashier
-   View order details

### 💰 Cashier Panel

-   View pending orders
-   Complete payments
-   Automatically update stock after payment

### 📦 Inventory Management

-   Ingredient tracking
-   Critical stock level control
-   Purchase price management
-   Unit management

### 📑 Recipe Management

Each product has its own recipe.

Example:

-   Latte
    -   200 ml Milk
    -   18 g Espresso

When a product is sold, the required ingredient amounts are
automatically deducted from stock.

### 📊 Reporting

-   Sales reports
-   Total sales
-   Product statistics
-   Daily sales monitoring

------------------------------------------------------------------------

# 🛠 Technologies

-   C#
-   Windows Forms (.NET)
-   Microsoft SQL Server
-   ADO.NET
-   Visual Studio 2022

------------------------------------------------------------------------

# 🗄 Database

Main database tables:

-   Users
-   Products
-   Ingredients
-   Recipes
-   RecipeDetails
-   Sales
-   SaleDetails
-   StockMovements

Database script is included in:

``` text
Database/KafeOtomasyonDB.sql
```

------------------------------------------------------------------------

# 📂 Project Structure

``` text
Cafe-Automation-System
│
├── Database
│   └── KafeOtomasyonDB.sql
│
├── KafeStokTakip
│
├── README.md
│
└── .gitignore
```

------------------------------------------------------------------------

# 🚀 Installation

1.  Clone the repository

``` bash
git clone https://github.com/lerenbayraktar03/Cafe-Automation-System.git
```

2.  Open the project in Visual Studio.

3.  Restore the SQL Server database using:

``` text
Database/KafeOtomasyonDB.sql
```

4.  Update your SQL Server connection string if necessary.

5.  Build and run the project.

------------------------------------------------------------------------

# 📸 Screenshots

Screenshots will be added soon.

-   Login Screen
-   Admin Panel
-   Staff Panel
-   Cashier Panel
-   Inventory Management
-   Reports

------------------------------------------------------------------------

# 🎯 Project Purpose

The main purpose of this project is to provide an efficient desktop
automation system for cafes by integrating:

-   Inventory Management
-   Recipe-Based Stock Control
-   Sales Management
-   User Authorization
-   Reporting

------------------------------------------------------------------------

# 👨‍💻 Developer

**Lütfü Eren Bayraktar**

Information Systems and Technologies

Okan University

Graduation Project -- 2026

GitHub: https://github.com/lerenbayraktar03

------------------------------------------------------------------------

## ⭐ If you like this project, don't forget to leave a star!


 
A full-stack cross-platform application built with **ASP.NET Core Web API** and **.NET MAUI**, hosted on **SmarterASP.NET**.

## Overview

**ProjectFramework** connects a cloud-hosted web admin portal with a cross-platform desktop and mobile app. Administrators can update application details, contact information, and a profile photo on the web, and retrieve those changes live inside the .NET MAUI client.

* **Live Web URL:** `https://stace4-001-site1.jtempurl.com/`

## Solution Structure

* **`ProjectFramework.Web`** — ASP.NET Core Web API, admin dashboard, and SQLite database (`PFDatabase.db`).
* **`ProjectFramework.App`** — .NET MAUI client application targeting **Windows** and **Android**.
* **`ProjectFramework.DS.Lib`** — Shared data models (`AppSettings`) and encryption utilities.
* **`ProjectFramework.BLL` & `ProjectFramework.Db.Lib`** — Business logic and SQLite data access layers.

## Key Features

* **Contact Settings Management:** Edit **Support Email**, **Contact Phone**, and **Contact Photo** through the web admin portal (`/api/Admin/MoreSettings`).
* **Live Cloud Sync:** Retrieve updated settings and images directly inside the .NET MAUI app using **Get Settings**.
* **Cross-Platform Support:** Configured to run on both Windows (`net8.0-windows`) and Android (`net8.0-android`).

## Demo Video
### 1. ProjectFramework Demo (Web)
[![ProjectFramework Demo](https://youtube.com)](https://youtu.be/PZK-M82MEdo)

### 2. ProjectFramework Android App Demo
[![ProjectFramework Android App Demo](https://youtube.com)](https://youtu.be/gg3mC275FGs)

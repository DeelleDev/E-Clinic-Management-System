# E-Clinic: Enterprise Hospital Resource Planning (HRP) 🏥

![Version](https://img.shields.io/badge/version-1.2.0-blue.svg?cacheSeconds=2592000)
![.NET](https://img.shields.io/badge/.NET-8.0-purple)
![Entity Framework](https://img.shields.io/badge/EF%20Core-Latest-green)
![Status](https://img.shields.io/badge/status-Stable-success)
---

## 📑 Table of Contents / Зміст
1. [About the Project / Про проект](#-about-the-project)
2. [Architecture & Tech Stack / Архітектура](#-architecture--tech-stack)
3. [Key Features / Функціонал](#-en-key-features)
4. [Code Spotlight / Технічні Рішення](#-code-spotlight-expression-trees)
5. [Database Schema / База Даних](#-database-schema)
6. [Installation / Інсталяція](#-installation--setup)
7. [Roadmap / Плани](#-roadmap)

---

## 🌟 About the Project

**E-Clinic** is a monolithic, desktop-based **Medical Information System (MIS)** developed to automate the operational workflow of private healthcare facilities. It bridges the gap between clinical data processing and administrative management.

> 🎓 **Academic Context:** Developed as a capstone project for the **"Databases"** discipline (3rd Year Bachelor's). The project received the highest distinction for its use of advanced Relational Database concepts ($3^{rd}$ NF) and implementation of custom UI controls.

**E-Clinic** — це монолітна інформаційна система (MIS), розроблена для автоматизації операційних процесів приватних медичних закладів. Система об'єднує клінічну роботу лікарів та адміністративне управління клінікою в єдиному інтерфейсі.

---

## 🏗 Architecture & Tech Stack

The application follows a modular **N-Tier Architecture**, separating the Data Access Layer (DAL) from the Presentation Layer (UI).

| Layer | Technology | Details |
| :--- | :--- | :--- |
| **Core / Runtime** | `.NET 8.0` (C# 12) | High-performance managed runtime. |
| **UI Framework** | `WPF` (Windows Presentation Foundation) | Uses XAML for layout and custom styles (`Clinic.Controls`). |
| **Data Access** | `Entity Framework Core` | Code-First / DB-First hybrid approach with Fluent API configuration. |
| **Database** | `Microsoft SQL Server` | Relational storage with strict referential integrity triggers. |
| **Reporting** | `iText7` & `EPPlus` | Programmatic PDF generation and Excel export engines. |
| **Analytics** | `LiveChartsCore` | Hardware-accelerated charting (SkiaSharp). |
| **Security** | `SHA-256` & `System.Security` | Cryptographic hashing for credentials. |

---

## 🚀 EN Key Features

### 1. 🛡️ Security & Access Control (Безпека та Контроль Доступу)

* **Secure Authentication:** User passwords are hashed using **SHA-256** before storage. Raw passwords never touch the database.
* **Role-Based Access Control (RBAC):**
  * **Admin:** Full access to financial data, employee management, and system logs.
  * **Registry:** Access to patient scheduling, registration, and basic search.
  * **Doctor:** Private access to assigned patients, medical records, and schedule viewing.
* **Audit Trail (Security Logs):** The system records every critical action (`UserActionLog`) including login times, data modifications, and deletions. This ensures full accountability.
* **Input Validation:** Strict **Regex** enforcement for phone numbers (`+380...`), emails, and password complexity rules (special chars, length, no repeating patterns).

### 2. 🤖 HR Automation & Administration (Адміністрування та HR)

* **Automated Onboarding Workflow:**
* One-click employee creation.
  * **Auto-Password Generation:** System generates a secure temporary password.
  * **SMTP Integration:** Automatically sends a "Welcome Email" to the new employee with their credentials and login instructions.
* **Database Maintenance:**
  * **Backup & Restore:** Built-in UI commands to execute SQL dumps and restore the database from backups without opening SSMS.
  * **Data Export:** Export lists of employees, patients, or financial records to **Excel (.xlsx)** via EPPlus.


### 3. 🏥 Electronic Health Records (EHR) (Електронна Медична Картка)

* **Patient 360° View:** A unified dashboard showing patient demographics, visit history, documents, and chronic conditions.
* **Digital Consultation:**
  * **Diagnosis Management:** Support for ICD-10 style coding.
  * **Prescriptions:** Digital medication logging with dosage and duration.
  * **Service Tracking:** Linking specific medical services to appointments for billing.
* **Advanced Document Management (DMS):**
  * **BLOB Storage:** PDF and Image files (X-Rays, Lab Results) are serialized and stored directly in the MS SQL database as binary data.
  * **Integrated Viewer:** Doctors can view PDF medical reports 
  * **inside the application** (using `PDFView4NET`) without external software.
* **Instant Reporting:** One-click generation of professional medical conclusions in **PDF** format using `iText7`.

### 4. 📅 Intelligent Scheduling System (Розумний Розклад)

* **Dynamic Timetable Engine:**
  * Generates time slots based on doctor's shift configuration.
  * Supports variable slot duration (20, 30, 40, 60 minutes).
* **Conflict Resolution:** Algorithms automatically prevent:
  * Double-booking (two patients at the same time).
  * Booking outside of working hours.
  * Booking during doctor's vacation/leave.
* **Week-by-Week Navigation:** Seamless switching between weeks to plan future visits.

### 5. 💰 Finance & Analytics (Фінанси та Аналітика)

* **Financial Accounting Module:**
  * Tracking of all clinic income (patient payments) and expenses (salaries, procurement).
  * Calculation of net profit in real-time.
* **Business Intelligence (BI) Dashboards:**
  * Powered by **LiveChartsCore (SkiaSharp)**.
  * **Patient Demographics:** Age distribution charts (0-18, 19-35, etc.).
  * **Trend Analysis:** Line charts showing visits per month.
  * **Service Popularity:** Pie charts identifying the most profitable medical services.
  * **Doctor Performance:** Bar charts comparing workload across staff.

### 6. 🛠️ Technical Engineering (Технічні Рішення)

* **Advanced Search & Filtering:**
  * **Expression Trees:** Implementation of dynamic LINQ queries in `IQueryableExtensions.cs` allows sorting by any column name passed as a string (Server-Side Sorting).
  * **Smart Autocomplete:** Custom WPF controls (`AutoCompleteTextBox`) for searching patients and diagnoses with input delay to reduce database load.
* **Data Integrity:**
  * **Transactional Safety:** Critical operations (like deleting a patient) check for dependencies (appointments, invoices) to prevent orphaned records.
  * **EF Core Fluent API:** Complex Many-to-Many relationships configured manually for maximum control over the schema.
  
---

## 🚀 UA Ключові Можливості

### 1. 🛡️ Security & Access Control (Безпека та Контроль Доступу)

* **Надійна автентифікація:** Паролі користувачів хешуються алгоритмом **SHA-256** перед збереженням. Паролі у відкритому вигляді ніколи не потрапляють до бази даних.
* **Рольова модель доступу (RBAC):**
  * **Адміністратор:** Повний доступ до фінансів, управління персоналом та системних логів.
  * **Реєстратура:** Доступ до запису пацієнтів, реєстрації та базового пошуку.
  * **Лікар:** Приватний доступ до призначених пацієнтів, медичних карток та перегляду розкладу.
* **Аудит дій (Security Logs):** Система записує кожну критичну дію (`UserActionLog`), включаючи час входу, зміну даних та видалення. Це гарантує повну підзвітність.
* **Валідація даних:** Сувора перевірка через **Regex** для номерів телефонів (`+380...`), електронної пошти та складності паролів (спецсимволи, довжина, відсутність повторень).

### 2. 🤖 HR Automation & Administration (Адміністрування та HR)

* **Автоматизований процес найму (Onboarding):**
  * Створення картки співробітника в один клік.
  * **Автогенерація паролів:** Система генерує надійний тимчасовий пароль.
  * **SMTP-інтеграція:** Автоматично надсилає "Вітальний лист" новому співробітнику з обліковими даними та інструкціями для входу.
* **Обслуговування бази даних:**
  * **Backup & Restore:** Вбудовані команди інтерфейсу для створення SQL-дампів та відновлення бази даних із резервних копій без відкриття SSMS.
  * **Експорт даних:** Вивантаження списків співробітників, пацієнтів або фінансових звітів у **Excel (.xlsx)** через бібліотеку EPPlus.

### 3. 🏥 Electronic Health Records (EHR) (Електронна Медична Картка)

* **Пацієнт 360°:** Єдиний дашборд, що показує демографію пацієнта, історію візитів, документи та хронічні стани.
* **Цифрова консультація:**
  * **Управління діагнозами:** Підтримка кодування в стилі МКХ-10 (ICD-10).
  * **Призначення:** Електронний запис медикаментів із дозуванням та тривалістю.
  * **Трекінг послуг:** Прив'язка конкретних медичних послуг до запису на прийом для білінгу.
* **Просунутий документообіг (DMS):**
  * **BLOB-сховище:** PDF-файли та зображення (рентген, результати аналізів) серіалізуються та зберігаються безпосередньо в БД MS SQL як бінарні дані.
  * **Вбудований переглядач:** Лікарі можуть переглядати медичні PDF-звіти **всередині програми** (використовуючи `PDFView4NET`) без зовнішнього ПЗ.
* **Миттєва звітність:** Генерація професійних медичних висновків у форматі **PDF** в один клік (бібліотека `iText7`).

### 4. 📅 Intelligent Scheduling System (Розумний Розклад)

* **Рушій динамічного розкладу:**
  * Генерує часові слоти на основі налаштувань зміни лікаря.
  * Підтримує змінну тривалість прийому (20, 30, 40, 60 хвилин).
* **Вирішення конфліктів:** Алгоритми автоматично запобігають:
  * Подвійному бронюванню (два пацієнти на один час).
  * Запису поза робочим часом.
  * Запису під час відпустки лікаря.
* **Потижнева навігація:** Зручне перемикання між тижнями для планування майбутніх візитів.

### 5. 💰 Finance & Analytics (Фінанси та Аналітика)

* **Модуль фінансового обліку:**
  * Відстеження всіх доходів клініки (платежі пацієнтів) та витрат (зарплати, закупівлі).
  * Розрахунок чистого прибутку в реальному часі.
* **BI-дашборди (Бізнес-аналітика):**
  * Реалізовано на **LiveChartsCore (SkiaSharp)**.
  * **Демографія пацієнтів:** Діаграми розподілу за віком (0-18, 19-35 тощо).
  * **Аналіз трендів:** Лінійні графіки відвідуваності по місяцях.
  * **Популярність послуг:** Кругові діаграми для визначення найбільш прибуткових медичних послуг.
  * **Ефективність лікарів:** Стовпчасті діаграми порівняння навантаження між персоналом.

### 6. 🛠️ Technical Engineering (Технічні Рішення)

* **Розширений пошук та фільтрація:**
  * **Expression Trees:** Реалізація динамічних LINQ-запитів у `IQueryableExtensions.cs` дозволяє сортувати за будь-якою назвою стовпця, переданою як рядок (Server-Side Sorting).
  * **Розумне автодоповнення:** Кастомні WPF-контроли (`AutoCompleteTextBox`) для пошуку пацієнтів та діагнозів із затримкою введення (debounce) для зменшення навантаження на БД.
* **Цілісність даних:**
  * **Транзакційна безпека:** Критичні операції (наприклад, видалення пацієнта) перевіряють залежності (записи, рахунки), щоб запобігти появі "сирітських" записів.
  * **EF Core Fluent API:** Складні зв'язки "Багато-до-Багатьох" налаштовані вручну для максимального контролю над схемою бази даних.


---

## 🗄 Database Schema

The database is normalized to the **3rd Normal Form (3NF)** to eliminate redundancy.

* **Primary Tables:** `Patients`, `Employees`, `Appointments`, `MedicalCards`.
* **Dictionary Tables:** `Services`, `Specialties`, `Diagnoses`.
* **Linking Tables:** `AppointmentServices` (Many-to-Many resolution), `SpecialtyServices`.

![Database Schema](./screenshots/image1.png)

---

## 📸 Interface Gallery / Галерея Інтерфейсу

### Dashboard & Analytics / Аналітика
| Financial Stats | Patients Demographics |
|:---:|:---:|
| <img src="screenshots/image54.png" width="400" alt="Financial Charts"> | <img src="screenshots/image57.png" width="400" alt="Patients Stats"> |
| **Doctor Workload** | **Backup & Restore & Data Export** |
| <img src="screenshots/image58.png" width="400" alt="Doctor Workload"> | <img src="screenshots/image59.png" width="400" alt="Services Stats"> |

### Clinical Workflow / Робота Лікаря
| Appointment Details | Integrated PDF Viewer |
|:---:|:---:|
| <img src="screenshots/image135.png" width="400" alt="Appointment"> | <img src="screenshots/image147.png" width="400" alt="PDF Viewer"> |
| **Patient Medical Card** | **Prescription Form** |
| <img src="screenshots/image140.png" width="400" alt="Medical History"> | <img src="screenshots/image142.png" width="400" alt="Add Medicine"> |

### Administration / Адміністрування
| Scheduling Grid | Security Audit Log |
|:---:|:---:|
| <img src="screenshots/image43.png" width="400" alt="Schedule"> | <img src="screenshots/image120.png" width="400" alt="Audit Logs"> |
| **Employee Management** | **Services & Price List** |
| <img src="screenshots/image36.png" width="400" alt="Workers"> | <img src="screenshots/image48.png" width="400" alt="Services"> |

---

## 🚀 Installation & Setup

### Prerequisites

* Windows 10/11
* .NET 8.0 SDK
* Microsoft SQL Server (Express or Developer)

### Step-by-Step

1. **Clone Repository**

2. **Database Initialization:**
* Open `Database/Database_Creation.sql` in SSMS.
* Execute the script to create schema and seed data.


3. **Configuration:**
* Modify `ClinicContext.cs`:


```csharp
optionsBuilder.UseSqlServer("Server=YOUR_SERVER;Database=Clinic;Trusted_Connection=True;TrustServerCertificate=True;");
```

* Update WorkersPage.xaml.cs with your SMTP credentials for email automation.

```csharp
private string myName = "your_name";
private string myEmail = "your_email@gmail.com";
private string myPassword = "your_app_password";
```

4. **Run:**
* Build and run via Visual Studio.



### 🔑 Default Credentials

| Role | Login | Password |
| --- | --- | --- |
| **Admin** | `cheshenko@mail.com` | `Password1!` |
| **Registrar** | `ponominna@mail.com` | `Password2!` |
| **Doctor** | `marina52@mail.com` | `Password3!` |

---

## 🗺 Roadmap

* [x] Basic CRM functionality
* [x] PDF & Excel Reports
* [x] SMTP Integration
* [ ] Migration to WPF MVVM (Prism)
* [ ] Integration with Google Calendar API
* [ ] Telegram Bot for patient notifications

---

### 👤 Author
**Dmytro Cheshenko**
*Student of Oles Honchar Dnipro National University*
*Faculty of Applied Mathematics and Information Technologies*
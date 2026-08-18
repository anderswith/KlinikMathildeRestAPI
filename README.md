# Klinik Mathilde API

This repository contains the C# backend and REST API for the Klinik Mathilde website.

The project was developed as part of an exam project where we worked with a real client, an independent beauty therapist. The website was developed specifically around the client's business and requirements.

The project was developed using an agile approach with weekly meetings with the client. These meetings were used to gather feedback, discuss requirements, and continuously adapt the solution throughout the development process.

---

## Functionality

* Custom appointment booking system
* Management of available appointment times
* Management of treatments and services
* Dynamic configuration of working hours and breaks
* User registration and login
* User and administrator authentication
* Password reset functionality
* Email notifications
* Storage and management of data in MS SQL Server

---

## Booking System

The application contains a custom-built booking system for managing appointments and availability.

The administrator can:

* Define available working hours
* Configure working days and times
* Dynamically place breaks during the working day
* Manage available treatments and services
* Keep track of customer bookings

The booking system uses this information to determine which appointment times are available to customers and prevents unavailable times from being booked.

---

## Authentication and Security

The API includes an authentication system for both customers and administrators.

* Token-based authentication
* Separate authorization for users and administrators
* Passwords are hashed before being stored in the database
* Password reset functionality

Passwords are never stored as plain text in the database.

---

## Email Service

An email service is used to automatically send emails for:

* Account registration confirmation
* Appointment booking confirmation
* Password reset requests

---

## Technology

* C# / .NET REST API
* MS SQL Server
* Token-based authentication
* HTTP / JSON
* Email service
* Onion Architecture

---

## Architecture

The backend is structured using an Onion Architecture approach to separate the core application logic from external dependencies such as the database and API.

### Domain

* Contains the core domain models and business concepts
* Represents data such as users, appointments, services, and availability

### Application / Business Logic

* Contains the application and business logic
* Handles booking rules, availability, user management, and other application workflows
* Keeps business logic separate from infrastructure concerns

### Infrastructure

* Handles database persistence
* Communicates with the MS SQL Server database
* Contains implementations related to external services such as email

### API

* Exposes the application's functionality through HTTP endpoints
* Handles incoming HTTP requests and JSON data
* Uses the underlying application layer to process requests

The layered structure keeps responsibilities separated and makes the application easier to maintain and extend.

---

## Database

MS SQL Server is used for persistent storage of:

* Users
* Appointments
* Services and treatments
* Working hours and availability
* Other data required by the booking system

---

## Development Process

The project was developed in collaboration with a real client using an agile development process.

Weekly meetings were held with the client throughout development to review progress, gather feedback, and adjust requirements. This allowed the application to be developed around the client's actual workflow rather than working from a fixed set of requirements defined at the beginning of the project.

---

## Purpose

The purpose of the project was to develop a custom website and booking solution based on the requirements of a real business while gaining experience with customer collaboration, requirement gathering, backend development, and iterative software development.

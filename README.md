# PolicyNotesService Microservice

### 🎯 1. Assignment Objectives

This project implements a lightweight microservice designed to manage internal notes related to customer insurance policies, strictly adhering to the specified technical constraints of the assignment.

***

### ⚙️ 2. Core Technical Implementation

| Component | Technology / Pattern | Rationale & Source Reference |
| :--- | :--- | :--- |
| **Platform** | **.NET 8 Minimal API** | Implements a high-performance, cross-platform architecture using top-level statements for minimal boilerplate. |
| **Architecture** | **Repository + Service Layers** | Achieves separation of concerns: **Service** handles business validation (e.g., Policy Number check), and **Repository** manages data access. |
| **Database** | **EF Core In-Memory** | Used for isolated and fast testing/development environments. |
| **Testing Core** | **xUnit & Moq** | Standard framework for writing modern .NET tests. |
| **Pro Feature** | **DB Isolation Override** | Custom factory logic ensures Integration Tests are isolated and future-proof (avoids conflicts if switching to a production database). |

***

### **3. Test Verification Cases**

Automated tests were implemented to verify both the application's business logic (Unit Tests) and the entire API pipeline (Integration Tests).

#### **3.1 Unit Tests (Logic Verification)**
* ✅ **Adding a Note:** Verifies that the service logic correctly delegates the call to the repository layer (using **Moq** to simulate the database).
* ✅ **Retrieving Notes:** Confirms the service can retrieve a collection of data from the mocked repository.

#### **3.2 Integration Tests (API Pipeline Verification)**
Integration tests use `WebApplicationFactory` to spin up the API and check HTTP behavior.

| Scenario | Requirement | Status Code Checked |
| :--- | :--- | :--- |
| **Creation** | `POST /notes` | **201 Created** |
| **List Retrieval** | `GET /notes` | **200 OK** |
| **Retrieve Specific** | `GET /notes/{id}` (Found) | **200 OK** |
| **Error Handling** | `GET /notes/{id}` (Missing) | **404 NotFound** |

***

### **4. Deliverables & Evidence**

The following evidence was captured to validate the assignment requirements:

* `01a_Project_Structure_Part1.png` / `01b_Project_Structure_Part2.png`
* `02_Test_Explorer_All_Passed.png`
* `03_API_Post_Success_Response.png` (Example of running API result)
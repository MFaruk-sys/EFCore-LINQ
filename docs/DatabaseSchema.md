# Database Schema

## Core Entities and Relations

```mermaid
graph TD
    subgraph User Management
        User[fa:fa-user User]
        UserProfile[fa:fa-address-card UserProfile]
    end

    subgraph Course System
        Course[fa:fa-book Course]
        UserCourse[fa:fa-graduation-cap UserCourse]
    end

    subgraph Order System
        Order[fa:fa-shopping-cart Order]
        OrderItem[fa:fa-list OrderItem]
        Product[fa:fa-box Product]
        Category[fa:fa-folder Category]
    end

    %% User Relations
    User -- 1:1 --> UserProfile
    User -- 1:N --> Order
    User -- 1:N --> UserCourse
    UserCourse -- N:1 --> Course

    %% Order Relations
    Order -- 1:N --> OrderItem
    OrderItem -- N:1 --> Product
    Product -- N:1 --> Category

    style User fill:#f9f,stroke:#333,stroke-width:2px
    style Course fill:#bbf,stroke:#333,stroke-width:2px
    style Order fill:#bfb,stroke:#333,stroke-width:2px
    style Product fill:#fbf,stroke:#333,stroke-width:2px
```

## Detailed Entity Relationship Diagram

```mermaid
erDiagram
    User ||--o| UserProfile : "Has One"
    User ||--o{ Order : "Has Many"
    User ||--o{ UserCourse : "Has Many"
    User }|--o{ Course : "Enrolls In"
    
    Course ||--o{ UserCourse : "Has Many"
    
    Order ||--o{ OrderItem : "Has Many"
    
    Product ||--o{ OrderItem : "Has Many"
    Product }|--|| Category : "Belongs To"

    User {
        int Id PK
        string Username
        string Email
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    UserProfile {
        int Id PK
        string FirstName
        string LastName
        datetime DateOfBirth
        int UserId FK
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    Course {
        int Id PK
        string Name
        string Description
        decimal Price
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    UserCourse {
        int Id PK
        int UserId FK
        int CourseId FK
        datetime EnrollmentDate
        datetime CompletionDate
        decimal Progress
        string Notes
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    Order {
        int Id PK
        datetime OrderDate
        decimal TotalAmount
        int UserId FK
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    OrderItem {
        int Id PK
        int Quantity
        decimal UnitPrice
        int OrderId FK
        int ProductId FK
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    Product {
        int Id PK
        string Name
        string Description
        decimal Price
        int Stock
        int CategoryId FK
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }

    Category {
        int Id PK
        string Name
        string Description
        byte[] RowVersion
        datetime CreatedAt
        bool IsDeleted
    }
```

## Clean Architecture Layers

```mermaid
graph TB
    subgraph Presentation[Presentation Layer]
        Console[ConsoleApp]
    end

    subgraph Core[Core Layer]
        Entities[Entities]
        Interfaces[Interfaces]
        DTOs[DTOs]
    end

    subgraph Infrastructure[Infrastructure Layer]
        Data[Data/DbContext]
        Repositories[Repositories]
        Services[Services]
    end

    Console --> Services
    Services --> DTOs
    Services --> Interfaces
    Repositories --> Interfaces
    Repositories --> Entities
    Data --> Entities

    style Presentation fill:#f9f,stroke:#333,stroke-width:2px
    style Core fill:#bbf,stroke:#333,stroke-width:2px
    style Infrastructure fill:#bfb,stroke:#333,stroke-width:2px
```

## Entity Relationships

### User
- Has one UserProfile (1:1)
- Has many Orders (1:N)
- Has many UserCourses (1:N)
- Enrolls in many Courses (N:M through UserCourse)

### Course
- Has many UserCourses (1:N)
- Has many enrolled Users (N:M through UserCourse)

### Order
- Belongs to one User (N:1)
- Has many OrderItems (1:N)

### Product
- Has many OrderItems (1:N)
- Belongs to one Category (N:1)

### Common Properties
All entities inherit from BaseEntity which includes:
- Id (PK)
- RowVersion (Concurrency Token)
- CreatedAt (Audit)
- IsDeleted (Soft Delete)

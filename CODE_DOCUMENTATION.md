# RevaliNow - Code Documentation

### Technologie Stack

| Laag | Technologie |
|------|-------------|
| **Backend** | ASP.NET Core 8.0 (.NET 8) |
| **Database** | SQL Server + Entity Framework Core 8.0 |
| **Frontend** | Vue.js 3 (Composition API) |
| **Frontend Tooling** | Vite + TypeScript + Bun |
| **Styling** | Tailwind CSS + DaisyUI |
| **Package Manager** | Bun (aanbevolen) / Node.js |
| **Authentication** | ASP.NET Core Identity |
| **API Documentation** | Swagger/OpenAPI |
| **Containerization** | Docker + Docker Compose |

---

## Architectuur

### Architectuur Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    CLIENT TIER (Vue.js 3)                   │
│  ┌──────────────┐  ┌─────────────┐  ┌───────────────────┐  │
│  │ Components   │  │   Stores    │  │   Types/Models    │  │
│  │ (UI)         │  │  (Pinia)    │  │  (TypeScript)     │  │
│  └──────────────┘  └─────────────┘  └───────────────────┘  │
│           ↓              ↓                    ↓              │
│         ┌──────────────────────────────────────────┐        │
│         │     Axios HTTP Client (API Calls)       │        │
│         └──────────────────────────────────────────┘        │
└─────────────────────────────────────────────────────────────┘
                          ↓↑ JSON/HTTP
┌─────────────────────────────────────────────────────────────┐
│                 API TIER (ASP.NET Core 8)                   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Controllers (v1) - API Endpoints                      │   │
│  │ ├─ AppointmentsController                            │   │
│  │ ├─ ExercisesController                              │   │
│  │ ├─ NotesController                                  │   │
│  │ ├─ PainIndicationsController                        │   │
│  │ └─ Identity Endpoints (Login/Register/Logout)      │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Services & Business Logic                            │   │
│  │ ├─ SeederService                                    │   │
│  │ └─ Custom Services                                  │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Middleware & Extensions                              │   │
│  │ ├─ CORS, Authentication, Authorization              │   │
│  │ └─ Swagger Documentation                            │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
                          ↓↑ SQL
┌─────────────────────────────────────────────────────────────┐
│               DATA TIER (SQL Server + EF Core)              │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Entity Framework Core DbContext                      │   │
│  │ ├─ ApplicationUser (ASP.NET Identity)               │   │
│  │ ├─ Exercise, ExercisePlan, FinishedExercise        │   │
│  │ ├─ Appointment, Note, PainIndication               │   │
│  │ ├─ PatientRevalidationDoctor                        │   │
│  │ └─ AuditLog                                         │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │ Database (SQL Server)                                │   │
│  │ ├─ Tabellen voor alle entiteiten                    │   │
│  │ ├─ Database Functions (fnIsUserInRole, etc.)        │   │
│  │ └─ Migraties voor versiebeheer                      │   │
│  └──────────────────────────────────────────────────────┘   │
└─────────────────────────────────────────────────────────────┘
```

---

## Backend (ASP.NET Core 8.0)

### Projectstructuur

```
RevaliNow.Server/
├── Application/
│   ├── ApplicationDbContext.cs      # EF Core DbContext - definieert alle tabellen
│   ├── ApplicationRoles.cs          # Rolledefinities (Patient, Doctor, Admin)
│   └── PaginatedResponse.cs         # Generieke paginatieresponse
│
├── Controllers/v1/
│   ├── AppointmentsController.cs    # CRUD voor afspraken
│   ├── ExercisesController.cs       # CRUD voor oefeningen
│   ├── NotesController.cs           # CRUD voor notities
│   └── PainIndicationsController.cs # CRUD voor pijnregistratie
│
├── DTO/                             # Data Transfer Objects
│   ├── AppointmentDTO.cs
│   ├── ExercisePerDayViewDTO.cs
│   ├── NoteDTO.cs
│   └── PainIndicationDTO.cs
│
├── Models/                          # Domain Models
│   ├── ApplicationUser.cs           # Extended ASP.NET Identity User
│   ├── Appointment.cs               # Afspraken model
│   ├── Exercise.cs                  # Oefeningen model
│   ├── ExercisePlan.cs              # Revalidatieplan
│   ├── FinishedExercise.cs          # Voltooide oefeningen tracking
│   ├── Note.cs                      # Notities in het plan
│   ├── PainIndication.cs            # Pijnregistratie
│   ├── PatientRevalidationDoctor.cs # Relatie patiënt-arts
│   ├── ExercisesPerDayView.cs       # Database view
│   └── AuditLog.cs                  # Audit trail
│
├── Extensions/
│   ├── ApplicationBuilderExtensions.cs       # Seeding extensies
│   ├── AuthorizeCheckOperationFilter.cs      # Swagger Authorize badge
│   ├── IdentityApiEndpointRouteBuilder*.cs  # Identity endpoints setup
│   └── ExtendedInfoResponse.cs
│
├── Migrations/                      # EF Core Migraties
│   ├── 20251010182208_AddAuthTables.cs
│   ├── 20251018121409_AddUserData.cs
│   ├── 20251025204300_AddCheckPatientRoleFunction.cs
│   └── ... meer migraties
│
├── Services/
│   └── SeederService.cs             # Database initialisatie
│
├── Seeders/                         # Database seeding
│   ├── ISeeder.cs                   # Interface
│   ├── RoleSeeder.cs                # Seed roles
│   └── SeederAttribute.cs           # Auto-discovery via attributes
│
├── Program.cs                       # Application entry point
├── appsettings.json                 # Configuratie
├── appsettings.Development.json     # Dev-specifieke config
├── Dockerfile                       # Docker image definition
└── docker-compose.yml               # Docker Compose setup
```

### Program.cs - Hoe de backend startup werkt

```csharp
// 1. DbContext configuratie (SQL Server)
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(connectionString));

// 2. Identity setup (ASP.NET Core Identity)
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

// 3. Token configuratie
// - Access tokens: 5 minuten geldigheidsduur
// - Refresh tokens: 14 dagen geldigheidsduur
builder.Services.AddOptions<BearerTokenOptions>(...)
    .Configure(options => { ... });

// 4. Controllers toevoegen met JSON cycles handling
builder.Services.AddControllers()
    .AddJsonOptions(options => 
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// 5. Swagger/OpenAPI
builder.Services.AddSwaggerGen(c => { ... });

// 6. Database initialisatie
// - Migrations uitvoeren
// - Seeding uitvoeren
using (var scope = app.Services.CreateScope()) {
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}
await app.SeedDatabaseAsync();
```

### Authentication Flow

```
1. REGISTRATIE
   Client POST /api/v1/register
   → { email, password }
   → Server: Hash wachtwoord, Create User
   → Response: accessToken, refreshToken

2. LOGIN
   Client POST /api/v1/login
   → { email, password }
   → Server: Validate credentials
   → Response: accessToken (5 min), refreshToken (14 dagen)

3. API CALLS
   Client GET /api/v1/exercises
   Header: Authorization: Bearer {accessToken}
   → Server: Validate token
   → Response: Data (if authorized)

4. TOKEN REFRESH
   Client POST /api/v1/refresh
   → { refreshToken }
   → Server: Generate new accessToken
   → Response: new accessToken

5. LOGOUT
   Client POST /api/v1/logout
   → Token wordt invalide gemaakt
```

---

## Frontend (Vue.js 3)

### Projectstructuur

```
revalinow.client/
├── src/
│   ├── components/          # Herbruikbare Vue componenten
│   │   ├── Common/          # Standaard UI componenten
│   │   ├── Layout/          # Layout componenten (Header, Sidebar)
│   │   └── Features/        # Feature-specifieke componenten
│   │
│   ├── stores/              # Pinia stores (State Management)
│   │   ├── auth-store.ts    # Authenticatie state
│   │   ├── user-store.ts    # User data state
│   │   └── notify-store.ts  # Notifications state
│   │
│   ├── types/               # TypeScript type definitions
│   │   ├── index.ts         # Globale types
│   │   ├── models.ts        # API response models
│   │   └── api.ts           # API types
│   │
│   ├── lib/                 # Utilities & helpers
│   │   ├── utils.ts         # General utilities (cn(), etc.)
│   │   ├── api.ts           # Axios instance & interceptors
│   │   └── constants.ts     # App constants
│   │
│   ├── App.vue              # Root component (Layout & Router)
│   ├── main.ts              # Application entry point
│   ├── index.css            # Global styles
│   └── shims-vue.d.ts       # Vue type declarations
│
├── public/                  # Static assets
│   └── favicon.ico
│
├── package.json             # Dependencies & scripts
├── vite.config.ts           # Vite configuration
├── tsconfig.json            # TypeScript configuration
├── eslint.config.ts         # ESLint configuration
└── index.html               # HTML entry point
```

### Styling Stack

- **Tailwind CSS 4.1** - Utility-first CSS framework
- **DaisyUI 5.2** - Component library op Tailwind
- **Lucide Vue Next** - Icon library
- **class-variance-authority** - Type-safe component variants
- **tailwind-merge** - Smart Tailwind class merging

### main.ts - Frontend Initialization

```typescript
import { createApp } from 'vue'
import { createPinia } from 'pinia'

// 1. App aanmaken
const app = createApp(App)

// 2. Pinia (State Management) setup
app.use(createPinia())

// 3. Router setup
app.use(router)

// 4. Mount aan DOM
app.mount('#app')
```

### Pinia Stores (State Management)

#### auth-store.ts
```typescript
export const useAuthStore = defineStore('auth', () => {
  // State
  const token = ref<string | null>(null)
  const refreshToken = ref<string | null>(null)
  const isAuthenticated = computed(() => !!token.value)
  
  // Actions
  const login = async (email: string, password: string) => {
    // POST /api/v1/login
    const response = await api.post('/login', { email, password })
    token.value = response.data.accessToken
    refreshToken.value = response.data.refreshToken
    localStorage.setItem('token', token.value)
    localStorage.setItem('refreshToken', refreshToken.value)
  }
  
  const logout = async () => {
    token.value = null
    refreshToken.value = null
    localStorage.removeItem('token')
    localStorage.removeItem('refreshToken')
  }
  
  return { token, isAuthenticated, login, logout }
})
```

#### notify-store.ts
```typescript
export const useNotifyStore = defineStore('notify', () => {
  const notifications = ref<Notification[]>([])
  
  const addNotification = (message: string, type: 'success' | 'error' | 'warning' | 'info') => {
    const notification = { id: Date.now(), message, type }
    notifications.value.push(notification)
    // Auto-remove na 5 seconden
    setTimeout(() => removeNotification(notification), 5000)
  }
  
  const removeNotification = (notification: Notification) => {
    notifications.value = notifications.value.filter(n => n.id !== notification.id)
  }
  
  return { notifications, addNotification, removeNotification }
})
```

## Database Schema

### Entity Relationships (ERD)

```
ApplicationUser (Extended IdentityUser)
├─── ICollection<Appointment> Appointments (als Patient)
├─── ICollection<Appointment> DoctorAppointments (als Doctor)
├─── ICollection<Note> Notes
├─── ICollection<PainIndication> PainIndications
├─── ICollection<ExercisePlan> ExercisePlans (als Patient)
└─── ICollection<PatientRevalidationDoctor> PatientDoctor

Exercise
└─── ICollection<ExercisePlan> ExercisePlans

ExercisePlan
└─── ICollection<FinishedExercise> FinishedExercises

FinishedExercise
└─── ExercisePlan

Appointment
├─── ApplicationUser Patient
└─── ApplicationUser Doctor

Note
└─── ApplicationUser Patient

PainIndication
└─── ApplicationUser Patient

PatientRevalidationDoctor
├─── ApplicationUser Patient
└─── ApplicationUser Doctor

AuditLog
└─── Tracks all changes
```

### Database Functies

SQL Server functions gedefinieerd in migrations:

1. **fnIsUserInRole(userId, roleName)** - Check of user een rol heeft
2. **fnIsValidURL(url)** - Validate URL format
3. **fnIsCompletedFrequencyValid(exercisePlanId, frequencyPerDay)** - Validate oefening frequentie

---

## Authentication & Authorization

### Bearer Token Flow

```
1. Client login → Krijgt accessToken (5 min) + refreshToken (14 dagen)
2. Elke API call: Header Authorization: Bearer {token}
3. Token verlopen? → Gebruik refreshToken om nieuw accessToken te krijgen
4. Logout → Tokens invalideren
```

## Best Practices

### Backend
- ✅ Gebruik async/await voor database calls
- ✅ Validate input in DTOs
- ✅ Log important actions (audit trail)
- ✅ Check authorization voor sensitive endpoints
- ✅ Use migrations voor database changes

### Frontend
- ✅ Use TypeScript interfaces/types voor API responses
- ✅ Handle loading/error states
- ✅ Use Pinia stores voor global state
- ✅ Keep components small en focused
- ✅ Use composition API voor better code organization

### Database
- ✅ Index frequently queried columns
- ✅ Use foreign keys voor referential integrity
- ✅ Archive old audit logs
- ✅ Regular backups
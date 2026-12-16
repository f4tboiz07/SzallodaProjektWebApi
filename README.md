# 🏨 Szálloda Projekt WebAPI

Egy umfassend ASP.NET Core 10 alapú hotel menedzsment rendszer, amely szobakezelést, vendégfoglalásokat, értékeléseket és riportokat támogat.

---

## 📋 Tartalomjegyzék

- [Alkalmazás indítása](#alkalmazás-indítása)
- [Üzleti szabályok](#üzleti-szabályok)
- [API végpontok](#api-végpontok)
- [Adatbázis séma](#adatbázis-séma)
- [Fejlesztési környezet](#fejlesztési-környezet)

---

## 🚀 Alkalmazás indítása

### Előfeltételek
- **.NET 10 SDK** vagy újabb
- **Visual Studio 2026** (vagy VS Code)
- **SQLite** (az alkalmazás már tartalmazza)

### Telepítési lépések

1. **Projekt klónozása**
   ```bash
   git clone https://github.com/f4tboiz07/SzallodaProjektWebApi
   cd SzallodaProjektWebApi/SzallodaProjektWebApi
   ```

2. **NuGet csomagok telepítése**
   ```bash
   dotnet restore
   ```

3. **Adatbázis inicializálása**
   ```bash
   dotnet ef database update
   ```
   > Az alkalmazás automatikusan betölt reprezentatív kezdeti adatokat.

4. **API indítása**
   ```bash
   dotnet run
   ```
   Az API alapértelmezésben a `https://localhost:5001` és `http://localhost:5000` portokon fut.

5. **API tesztelése**
   - Swagger UI: `https://localhost:5001/swagger/index.html`
   - HTTP fájl: Megnyitható `SzallodaProjektWebApi.http` a Visual Studioval

---

## 📋 Üzleti szabályok

### Szobák (Rooms)
- Minden szoba egy szobatípushoz tartozik
- A szobák aktiválhatók/deaktiválhatók (`IsActive` property)
- **Csak aktív szobákat** lehet foglalni
- Szobaszámok egyediek az épületben

### Szobatípusok (RoomTypes)
- Meghatározzák az ár/éjszakát és a kapacitást
- Kapacitás: **1-10 fő**
- Ár: **Pozitív érték szükséges**
- Szobatípus nevek egyediek

### Vendégek (Guests)
- Email cím: **egyedi** az egész rendszerben
- Regisztrációs dátum: Automatikus beállítás
- Nélkülöz kötelező személy-azonosítási adatokat (OTP kompatibilitás)

### Foglalások (Bookings)

#### Foglalási státuszok
1. **Függő (Fuggo)** - Új foglalás, függőben
2. **Megerősített (Megerositett)** - Vendég megerősítette
3. **Bejelentkezve (Bejelentkezett)** - Vendég megérkezett
4. **Kijelentkezve (Kijelentkezett)** - Foglalás lezárult
5. **Lemondott (Lemondott)** - Lemondott foglalás

#### Szabályok
- **Dátumok**: `CheckOut > CheckIn` - Kötelező
- **Vendégek száma**: Legalább 1, nem haladhatja meg a szoba típusának kapacitását
- **Konfliktusok kikezelése**: 
  - Ugyanaz a szoba nem foglalható párhuzamosan
  - A "Lemondott" foglalások nem blokkolnak más foglalásokat
- **Létrehozás**: Csak a mai napnál későbbi dátumra lehet foglalni
- **Lemondás**: Csak az érkezés napja előtt lehet lemondani

#### Ár számítása
```
TotalPrice = (CheckOut.Date - CheckIn.Date).Days × RoomType.PricePerNight
```

#### Státusz váltások (megengedett átmenetek)
```
Függő → Megerősített ✓
Függő → Lemondott ✓

Megerősített → Bejelentkezve ✓
Megerősített → Lemondott ✓

Bejelentkezve → Kijelentkezve ✓
```

### Értékelések (Reviews)
- **Rating**: 1-5 csillag (kötelező)
- **Megjegyzés**: Opcionális szöveges értékelés
- **Foglaláshoz kötött**: Csak befejezett foglalásokhoz adható
- **Egy értékelés foglalásként**: Egy foglalásnak csak egy értékelése lehet

---

## 🔌 API Végpontok

### 📌 Szobatípusok (RoomTypes)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/roomtypes` | Összes szobatípus listázása (korlátozások: 1-100 start/oldalon) |
| **GET** | `/api/roomtypes/{id}` | Adott szobatípus részletei |
| **POST** | `/api/roomtypes` | Új szobatípus létrehozása |
| **PATCH** | `/api/roomtypes/{id}` | Szobatípus módosítása (részleges) |
| **DELETE** | `/api/roomtypes/{id}` | Szobatípus törlése |

**Szobatípus létrehozás Request Body:**
```json
{
  "name": "Luxus szoba",
  "capacity": 2,
  "pricePerNight": 150.0,
  "description": "5 csillagos szoba nagy ággyal"
}
```

---

### 🏢 Szobák (Rooms)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/rooms` | Szobák szűrthetően (roomTypeId, floor, isActive) |
| **GET** | `/api/rooms/{id}` | Adott szoba részletei |
| **POST** | `/api/rooms` | Új szoba létrehozása |
| **PATCH** | `/api/rooms/{id}` | Szoba módosítása |

**Szoba létrehozás Request Body:**
```json
{
  "number": 203,
  "floor": 2,
  "roomTypeId": 2,
  "isActive": true
}
```

**Szobamódosítás (pl. deaktiválás):**
```json
{
  "isActive": false
}
```

---

### 👥 Vendégek (Guests)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/guests` | Vendégek listázása (lapozás) |
| **GET** | `/api/guests/{id}` | Adott vendég részletei |
| **POST** | `/api/guests` | Új vendég regisztrálása |
| **PATCH** | `/api/guests/{id}` | Vendégi adatok módosítása |

**Vendég regisztrálás Request Body:**
```json
{
  "name": "Szabó István",
  "email": "szabo.istvan@example.com",
  "phone": "+36701234567"
}
```

---

### 📅 Foglalások (Bookings)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/bookings` | Foglalások szűrthetően (from, to, status, guestId) |
| **GET** | `/api/bookings/{id}` | Adott foglalás részletei |
| **POST** | `/api/bookings` | Új foglalás létrehozása |
| **PATCH** | `/api/bookings/{id}/status` | Foglalási státusz módosítása |

**Foglalás létrehozás Request Body:**
```json
{
  "guestId": 1,
  "roomId": 3,
  "checkIn": "2027-01-15T08:00:00Z",
  "checkOut": "2027-01-18T08:00:00Z",
  "numberOfGuests": 2
}
```

**Válaszpélda (GET):**
```json
{
  "id": 1,
  "guestId": 1,
  "guestName": "Nagy János",
  "roomId": 3,
  "roomNumber": 201,
  "checkIn": "2026-12-14T08:04:20Z",
  "checkOut": "2026-12-16T08:04:20Z",
  "numberOfGuests": 2,
  "status": "Kijelentkezett",
  "totalPrice": 160.0,
  "createdAt": "2026-12-11T08:04:20Z"
}
```

**Státusz frissítés Request Body:**
```json
{
  "status": "Megerositett"
}
```

Lehetséges státuszok: `Fuggo`, `Megerositett`, `Bejelentkezett`, `Kijelentkezett`, `Lemondott`

---

### ⭐ Értékelések (Reviews)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/reviews` | Értékelések listázása (lapozás) |
| **GET** | `/api/reviews/{id}` | Adott értékelés részletei |
| **POST** | `/api/reviews` | Új értékelés hozzáadása |
| **PATCH** | `/api/reviews/{id}` | Értékelés módosítása |

**Értékelés létrehozás Request Body:**
```json
{
  "bookingId": 1,
  "rating": 5,
  "comment": "Kitűnő szoba, remek kiszolgálás!"
}
```

---

### 📊 Riportok (Reports)

| Metódus | Végpont | Leírás |
|---------|---------|--------|
| **GET** | `/api/reports/occupancy` | Szobatípusonkénti foglaltsági arány |
| **GET** | `/api/reports/ratings` | Szobatípusonkénti átlag értékelés |

**Válaszpélda (Occupancy):**
```json
[
  {
    "roomTypeName": "Kétágyas szoba",
    "totalRooms": 3,
    "occupiedRooms": 2,
    "occupancyPercentage": 66.67
  }
]
```

---

## 🗄️ Adatbázis Séma

### Táblastruktúra

```
RoomTypes
├── id (PK)
├── name (UNIQUE)
├── capacity (1-10)
└── pricePerNight (> 0)

Rooms
├── id (PK)
├── number (UNIQUE)
├── floor
├── isActive (default: true)
├── roomTypeId (FK)
└── bookings (1:N kapcsolat)

Guests
├── id (PK)
├── name
├── email (UNIQUE)
├── phone
├── registeredAt
└── bookings (1:N kapcsolat)

Bookings
├── id (PK)
├── guestId (FK)
├── roomId (FK)
├── checkIn
├── checkOut (> checkIn)
├── numberOfGuests (≥ 1)
├── status (enum)
├── totalPrice (≥ 0)
├── createdAt
├── guest (N:1)
├── room (N:1)
└── review (1:1)

Reviews
├── id (PK)
├── bookingId (FK, UNIQUE)
├── rating (1-5)
├── comment
├── createdAt
└── booking (1:1)
```

---

## 💻 Fejlesztési Környezet

### Technológiák
- **Framework**: ASP.NET Core 10
- **Adatbázis**: Entity Framework Core (SQLite)
- **API stílus**: RESTful
- **Dokumentáció**: Swagger/OpenAPI

### Projektstruktura

```
SzallodaProjektWebApi/
├── Controllers/          # API végpontok
├── Models/               # Adatmodellek
├── DTOs/                # Adattranszfer objektumok
├── Data/                # DbContext és seed data
├── Migrations/          # EF Core migrációk
├── Program.cs           # Alkalmazás indítása
├── appsettings.json     # Konfigurálás
└── SzallodaDb.db        # SQLite adatbázis
```

### Fejlesztőeszközök

**Visual Studio 2026-ban:**
- Debugger támogatás
- IntelliSense
- Database Explorer – adatbázis kezeléshez

**Parancssor:**
```bash
# API indítása fejlesztési módban
dotnet run

# Hot reload engedélyezése (módosítások megjelenik automatikusan)
dotnet watch run

# Build tesztelés
dotnet build

# Migrációk kezelése
dotnet ef migrations add MigrationName
dotnet ef database update
dotnet ef database rollback
```

---

## 📝 Minta adatok

Az alkalmazás automatikusan betölt:
- **3 szobatípus** (Egyágyas, Kétágyas, Apartman)
- **8 szoba** (különböző szinteken és típusokkal)
- **5 vendég** (regisztrációs történettel)
- **10 foglalás** (különböző státuszokkal)
- **3 értékelés** (5 csillaggal értékelt foglalásokhoz)

Az adatok 2026-12-16-os referencia dátumra pontosak a teszteléshez.

---

## 🔐 Biztonsági megjegyzések

- Az alkalmazás nincs autentikációval/autorizációval felszerelve (fejlesztési verziója)
- Éles helyzetben ajánlott JWT vagy OAuth 2.0 implementálása
- CORS korlátozás beállítása szükséges (jelenleg nyitott)

---

## 📧 Támogatás

Problémák esetén nyiss GitHub issue-t: [GitHub Issues](https://github.com/f4tboiz07/SzallodaProjektWebApi/issues)

---

## 📄 Licencia

MIT License - Lásd LICENSE fájlot.

---

**Létrehozva**: 2026. december 16.  
**Utolsó frissítés**: 2026. december 16.
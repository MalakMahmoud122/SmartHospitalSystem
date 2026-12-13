# 🏥 Smart Hospital Management System


An integrated desktop healthcare management system engineered in **C# (.NET Windows Forms)** that unifies hospital reception, bed occupancy, pharmacy inventory, diagnostic ordering, and patient medical records around a **single synchronized patient lifecycle**.

> **Core Engineering Constraint:** Every data structure in this system is **built completely from scratch** using manual arrays, custom nodes, and pointers—strictly avoiding built-in `System.Collections.Generic` structures (`List<T>`, `Queue<T>`, `Stack<T>`).

---

## ✨ End-to-End Integrated Clinical Workflow

1. **Live Hospital Dashboard & Categorized Wards (`2D Array`):**
   * Real-time top KPI cards tracking **Today's Patients**, **Occupied Rooms**, **Available Rooms**, and **Critical Cases**.
   * Color-coded `3 × 4` room grid divided into **Regular Wards (`R101–R104`)**, **Emergency Rooms (`ER201–ER204`)**, and **Operating Theaters (`OR301–OR304`)** with a persistent admission panel and one-click patient discharge.
2. **Sorted Pharmacy Inventory & Dispensing (`Binary Search Tree`):**
   * Alphabetically indexed medication stock with recursive insertion, automatic quantity merging on restock, low-stock warnings (`< 10` units), direct linking to active patients, and isolated **Undo**.
3. **Diagnostic Orders (`Lab & Radiology`):**
   * Rapid selection of active patients and standardized tests (`CBC`, `Chest X-Ray`, `Brain MRI`, `CT Scan`, `Ultrasound`), attaching orders directly to the patient's medical profile with isolated **Undo**.
4. **Unified Patient Medical Record (`Doubly Linked List` & `LIFO Stack`):**
   * Bidirectional navigation (`Previous` / `Next`) across admitted and discharged patients, displaying room assignment, admission timestamp, dispensed medications, ordered scans, and the full hospital activity timeline in one unified view.

---

## 📊 Data Structures & Complexity Analysis

| Module | Data Structure | Underlying Implementation | Key Operations | Time Complexity (Avg / Worst) |
| :--- | :--- | :--- | :--- | :--- |
| **Dashboard & Wards** | `2D Array` (`RoomMatrix`) | Contiguous `3 × 4` `Room` grid | `GetRoom`, `Assign`, `Release` | **O(1)** / **O(1)** |
| **Pharmacy Stock** | `Binary Search Tree` (`PharmacyBST`) | Recursive `Left`/`Right` nodes | `Insert`, `FindByName`, `InOrder` | **O(log n)** / **O(n)** |
| **Patient Records** | `Doubly Linked List` (`PatientList`) | Bidirectional `Next`/`Prev` + embedded chains | `AddLast`, `Next`/`Prev`, `FindById` | **O(1)** / **O(n)** |
| **Department Undo & Audit** | `LIFO Stack` (`ActionStack`) | Pointer-based `top` nodes | `Push`, `Pop` (Undo) | **O(1)** / **O(1)** |

---

## 📂 Project Structure

```text
SmartHospitalSystem/
├── Models/                               # Core Domain Entities & Embedded Chains
│   ├── Patient.cs                        # Patient profile + embedded Meds & Labs lists
│   ├── Room.cs                           # Categorized room state & occupancy tracking
│   ├── Medicine.cs                       # Pharmacy item & low-stock threshold logic
│   └── MedicalAction.cs                  # Clinical action record for Undo & Audit
│
├── DataStructures/                       # Custom Data Structures (Zero Built-in Collections)
│   ├── RoomMatrix.cs                     # 3x4 2D Array implementation
│   ├── MedicineNode.cs                   # Recursive Binary Search Tree (PharmacyBST)
│   ├── PatientNode.cs & PatientList.cs   # Bidirectional Doubly Linked List
│   └── ActionStack.cs                    # LIFO Stack for isolated Undo & Audit Log
│
└── UI (Partial Forms)/                   # Modular Windows Forms Interface
    ├── Form1.cs                          # Main layout, sidebar navigation & KPI cards
    ├── Form1.Rooms.cs                    # Categorized room grid & admission panel
    ├── Form1.Pharmacy.cs                 # BST Pharmacy & Lab/Radiology views
    └── Form1.Records.cs                  # Unified patient medical profile & timeline
```

---

## 🖼️ User Interface Preview

### 1. Dashboard & Categorized Rooms
![Dashboard and Rooms](screenshots/dashboard.png)

### 2. Pharmacy Inventory & Dispensing
![Pharmacy Stock](screenshots/pharmacy.png)

### 3. Lab Tests & Radiology Diagnostics
![Lab and Radiology](screenshots/lab.png)

### 4. Unified Patient Medical File
![Patient Records](screenshots/records.png)

---

## 🚀 How to Run

1. Clone this repository:
   ```bash
   git clone https://github.com/MalakMahmoud122/SmartHospitalSystem
   ```
2. Open `SmartHospitalSystem.sln` in **Visual Studio 2022** (or newer) with the **.NET Desktop Development** workload installed.
3. Press **`F5`** (or click **Start**) to build and launch the application.

---

## 👩‍💻 Author & Contributors

* **Malak Mahmoud** — *Binary Search Tree (`PharmacyBST`) & Medicine Model, System Architecture, and Full Windows Forms GUI Integration.*
* **Menna** — *LIFO Stack (`ActionStack`) & Medical Action Model.*
* **Mariam** — *Doubly Linked List (`PatientList`) & Patient Model.*
* **Jana** — *2D Array (`RoomMatrix`) & Room Model.*
*

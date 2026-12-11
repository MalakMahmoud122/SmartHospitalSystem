🏥 Smart Hospital & Emergency Response Management System



A desktop healthcare management application engineered in C# (.NET Windows Forms) to solve real-world hospital bottlenecks—such as emergency triage delays, manual ICU bed tracking, and prescription errors.
Core Engineering Constraint: Every data structure in this system is built completely from scratch using custom nodes, pointers, and memory-aligned arrays—strictly avoiding built-in System.Collections.Generic structures (List<T>, Queue<T>, Stack<T>).

✨ Key Features & Architecture

The system follows a clean Separation of Concerns architecture (Models, DataStructures, and modular Partial Forms UI):
1. Automated Severity Scoring (OOP & Encapsulation): Automatically computes a clinical severity score (1–10) from real-time patient vitals (HeartRate and OxygenLevel) upon instantiation.
2. Real-Time ICU Bed Matrix (2D Array): Visualizes hospital floors and rooms as an interactive color-coded grid (Available vs. Occupied) with constant-time O(1) direct memory access.
3. Smart Emergency Triage (Priority Queue): Dynamically orders incoming ER patients by medical severity rather than arrival time (FIFO), ensuring critical cases are treated first.
4. Bidirectional Patient Records (Doubly Linked List): Enables seamless forward/backward (Next / Previous) navigation and dynamic insertion/deletion of patient profiles.
5. Clinical Action Audit & Safety (Stack - LIFO): Logs prescriptions and lab orders in real time, providing an instant O(1) Undo (Pop) mechanism to prevent medication errors.
6. Pharmacy Inventory Indexing (Binary Search Tree): Organizes medications by unique codes using recursive insertion, O(log n) binary search, and In-Order Traversal for sorted retrieval.

## 📊 Data Structures & Complexity Analysis

| Module | Data Structure | Underlying Implementation | Key Operations | Time Complexity (Avg / Worst) |
| :--- | :--- | :--- | :--- | :--- |
| **ICU Rooms** | `2D Array` (`RoomMatrix`) | Contiguous `Room` grid | `BookRoom`, `ReleaseRoom`, `GetRoom` | **O(1)** / **O(1)** |
| **Emergency ER** | `Priority Queue` (`TriageQueue`) | Singly-linked sorted nodes | `Enqueue` / `Dequeue`, `Peek` | **O(n)** / **O(1)** |
| **Patient Records** | `Doubly Linked List` (`PatientList`) | Bidirectional `Next`/`Prev` nodes | `AddLast`, `MoveNext` / `DeleteById` | **O(1)** / **O(n)** |
| **Clinical Actions** | `Stack` (`ActionStack`) | LIFO pointer-based nodes (`top`) | `Push`, `Pop` (Undo), `Peek` | **O(1)** / **O(1)** |
| **Pharmacy Stock** | `Binary Search Tree` (`PharmacyBST`) | Recursive `Left`/`Right` child nodes | `Insert`, `Search` / `InOrderTraversal` | **O(log n)** / **O(n)** |


## 📂 Project Structure

```text
SmartHospitalSystem/
├── Models/                               # Core Domain Entities & Encapsulation
│   ├── Patient.cs                        # Patient vitals & automated severity calculation
│   ├── Room.cs                           # Room state & patient assignment
│   ├── Medicine.cs                       # Pharmacy item entity
│   └── MedicalAction.cs                  # Clinical log node entity
│
├── DataStructures/                       # Custom Data Structures (Zero Built-in Collections)
│   ├── RoomMatrix.cs                     # 2D Array implementation
│   ├── Node.cs & TriageQueue.cs          # Priority Queue implementation
│   ├── PatientNode.cs & PatientList.cs   # Doubly Linked List implementation
│   ├── ActionStack.cs                    # LIFO Stack implementation
│   └── PharmacyBST.cs                    # Recursive Binary Search Tree implementation
│
└── UI (Partial Forms)/                   # Modular Windows Forms Interface
    ├── Form1.cs                          # Main shell & sidebar navigation
    ├── Form1.Rooms.cs                    # Interactive 2D room grid view
    ├── Form1.Emergency.cs                # Priority triage queue view
    ├── Form1.Records.cs                  # Bidirectional patient records view
    ├── Form1.Actions.cs                  # Clinical action history & Undo view
    └── Form1.Pharmacy.cs                 # Sorted BST pharmacy inventory view
```

🖼️ User Interface Preview


1. ICU Rooms Matrix (2D Array)
![ICU Rooms](screenshots/rooms.png.png)

2. Smart Emergency Triage (Priority Queue)
![Emergency Triage](screenshots/emergency.png.png)

3. Pharmacy Inventory (Binary Search Tree)
![Pharmacy BST](screenshots/pharmacy.png.png)

4. Patient Records (Doubly Linked List)
![Patient Records](screenshots/records.png.png)

5. Clinical Actions & Undo (Stack)
![Clinical Actions](screenshots/actions.png.png)

🚀 How to Run

1. Clone this repository:bash
git clone https://github.com/MalakMahmoud122/SmartHospitalSystem.git
2. Open SmartHospitalSystem.sln in Visual Studio 2022 (or newer) with the .NET Desktop Development workload installed.
3. Press F5 (or click Start) to build and launch the application.

👩‍💻 Author & Contributors

• Malak Mahmoud — System Architecture, Core OOP Models, 2D Array (RoomMatrix), Binary Search Tree (PharmacyBST), and Full Windows Forms GUI Integration.
• Menna, Mariam, and Jana — Contributors to Priority Queue, Doubly Linked List, and LIFO Stack modules.

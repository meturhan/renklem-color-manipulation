# Renklem — Color Manipulation & Animation Tool

**A C# WinForms application for exploring the ARGB color model with real-time color preview, a color picker dialog, and multi-threaded color cycling animation.**

![Language](https://img.shields.io/badge/language-C%23-blue)
![Platform](https://img.shields.io/badge/platform-.NET%20WinForms-green)
![IDE](https://img.shields.io/badge/IDE-Visual%20Studio%202008-9cf)

---

## Overview

Renklem (short for *Renk* + *lem*, Turkish wordplay on "color processing") is a university project from **May 2008** (Sakarya University, Computer Science) that demonstrates **color manipulation using the ARGB integer model**, **multi-threaded animation**, and **standard color picker dialogs** in Windows Forms.

The application allows users to:
- Enter an **ARGB integer value** and see the corresponding color in real-time
- Use a **color picker dialog** to select colors visually
- Start a **background thread** that cycles through all possible ARGB colors in an animation loop

---

## Features

### 🎨 ARGB Integer Input
- `NumericUpDown` control accepts values from `Int32.MinValue` to `Int32.MaxValue`
- `Color.FromArgb(int)` converts the integer to a .NET `Color` object
- The panel background updates in real-time as the value changes
- Demonstrates how colors are represented as 32-bit integers (8 bits each for Alpha, Red, Green, Blue)

### 🖌️ Color Picker
- Standard Windows `ColorDialog` for visual color selection
- Opens on button click with `colorDialog1.ShowDialog()`

### 🔄 Multi-Threaded Animation
- Background thread created with `new Thread(new ThreadStart(renkDegistir))`
- Cycles through ARGB values from `0` to `Int32.MinValue` in steps of `-10000`
- Updates the panel color every 100ms (`Thread.Sleep(100)`)
- **Important**: Uses `CheckForIllegalCrossThreadCalls = false` to allow UI updates from the background thread (noted as a "bad practice" in the code comments!)

---

## How It Works

### ARGB Color Model

The ARGB color model packs four channels into a single 32-bit integer:

| Bits  | Channel | Range        |
|-------|---------|--------------|
| 24-31 | Alpha   | 0 (transparent) – 255 (opaque) |
| 16-23 | Red     | 0–255        |
| 8-15  | Green   | 0–255        |
| 0-7   | Blue    | 0–255        |

`Color.FromArgb(int argb)` decodes this integer into a managed `Color` object.

### Animation Thread

```csharp
private void button1_Click(object sender, EventArgs e)
{
    Panel.CheckForIllegalCrossThreadCalls = false;  // Allow cross-thread UI access
    t = new Thread(new ThreadStart(renkDegistir));
    t.Start();
}

public void renkDegistir()
{
    while (true)
    {
        for (int i = 0; i > Int32.MinValue; i -= 10000)
        {
            Color c = Color.FromArgb(i);
            panel1.BackColor = c;
            panel1.Update();
            Thread.Sleep(100);
        }
    }
}
```

The animation runs in an infinite loop, cycling through ARGB values. Each step decrements by 10,000, creating a visible color cycling effect. The thread is aborted when the form closes (`FormClosed` event).

---

## Project Structure

```
Renklem_1/
├── Form1.cs              # Main form with color + threading logic (73 lines)
├── Form1.Designer.cs     # WinForms designer code
├── Form1.resx            # Form resources
├── Program.cs            # Application entry point
├── Renklem_1.csproj      # Project file
└── Properties/           # Assembly info
Renklem_1.sln             # Visual Studio solution file
```

---

## Building & Running

1. **Prerequisites**: .NET Framework 2.0+, Visual Studio 2008+
2. Open `Renklem_1.sln` in Visual Studio
3. Build and run (F5)
4. Try entering different ARGB integer values or click the color picker button
5. Click **"Başlat"** (Start) to begin the color cycling animation

> **Note**: The animation runs in an infinite loop. Close the form to stop it.

---

## Concepts Demonstrated

| Concept | Implementation |
|---------|---------------|
| **ARGB Color Model** | 32-bit integer encoding with Alpha, Red, Green, Blue channels |
| **Color.FromArgb()** | Decoding integer values to .NET Color objects |
| **Multi-threading** | Background thread for continuous animation |
| **Thread Lifecycle** | Thread creation, start, and abort on form close |
| **Cross-thread UI** | `CheckForIllegalCrossThreadCalls = false` (noted as unsafe) |
| **NumericUpDown** | Integer value input with min/max bounds |
| **ColorDialog** | Standard Windows color picker |

---

## License

Academic project — provided as-is for educational purposes.

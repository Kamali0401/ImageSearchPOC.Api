namespace ImageSearch.Api.Data;

public static class MockProductCatalog
{
    public static readonly List<Product> Products = new()
    {
        // ── ICs ──────────────────────────────────────────────────────────────
        new Product("PRD-IC001", "NE555 Timer IC", "ICs", 0.45m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=NE555+Timer+IC",
            new[] { "ic", "chip", "timer", "ne555", "dip8", "dip", "555 timer", "oscillator", "pulse generator" }),

        new Product("PRD-IC002", "LM741 Op-Amp IC", "ICs", 0.60m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=LM741+Op-Amp+IC",
            new[] { "ic", "chip", "opamp", "lm741", "analog", "amplifier", "dip8", "operational amplifier" }),

        new Product("PRD-IC003", "ATmega328P Microcontroller", "ICs", 2.80m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=ATmega328P+MCU",
            new[] { "ic", "microcontroller", "arduino", "avr", "atmega", "atmega328", "dip28", "mcu", "chip" }),

        new Product("PRD-IC004", "L293D Motor Driver IC", "ICs", 1.20m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=L293D+Motor+Driver",
            new[] { "ic", "chip", "motor driver", "l293d", "h-bridge", "robotics", "dip16", "driver ic" }),

        new Product("PRD-IC005", "LM7805 Voltage Regulator", "ICs", 0.35m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=LM7805+Voltage+Reg",
            new[] { "ic", "chip", "voltage regulator", "lm7805", "5v", "linear regulator", "to220", "power ic" }),

        new Product("PRD-IC006", "CD4017 Decade Counter IC", "ICs", 0.55m,
            "https://via.placeholder.com/400x300/0d1117/00d4ff?text=CD4017+Counter+IC",
            new[] { "ic", "chip", "counter", "cd4017", "cmos", "decade counter", "dip16", "logic ic" }),

        // ── Transistors ──────────────────────────────────────────────────────
        new Product("PRD-T001", "BC547 NPN Transistor", "Transistors", 0.10m,
            "https://via.placeholder.com/400x300/0d1117/00ff88?text=BC547+NPN",
            new[] { "transistor", "npn", "bc547", "to92", "bjt", "3 pin", "switching", "small signal" }),

        new Product("PRD-T002", "BC557 PNP Transistor", "Transistors", 0.10m,
            "https://via.placeholder.com/400x300/0d1117/00ff88?text=BC557+PNP",
            new[] { "transistor", "pnp", "bc557", "to92", "bjt", "3 pin", "switching", "small signal" }),

        new Product("PRD-T003", "2N2222 NPN Transistor", "Transistors", 0.12m,
            "https://via.placeholder.com/400x300/0d1117/00ff88?text=2N2222+NPN",
            new[] { "transistor", "npn", "2n2222", "to92", "bjt", "switch", "amplifier", "general purpose" }),

        new Product("PRD-T004", "IRF540N Power MOSFET", "Transistors", 0.85m,
            "https://via.placeholder.com/400x300/0d1117/00ff88?text=IRF540N+MOSFET",
            new[] { "mosfet", "transistor", "irf540", "irf540n", "to220", "power transistor", "n-channel", "switching" }),

        new Product("PRD-T005", "TIP31C NPN Power Transistor", "Transistors", 0.45m,
            "https://via.placeholder.com/400x300/0d1117/00ff88?text=TIP31C+Power+NPN",
            new[] { "transistor", "npn", "tip31c", "to220", "bjt", "power transistor", "darlington" }),

        // ── Resistors ────────────────────────────────────────────────────────
        new Product("PRD-R001", "1K Ohm Resistor", "Resistors", 0.05m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=1K+Ohm+Resistor",
            new[] { "resistor", "1k", "1kohm", "axial", "ohm", "color bands", "carbon film", "through hole" }),

        new Product("PRD-R002", "10K Ohm Resistor", "Resistors", 0.05m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=10K+Ohm+Resistor",
            new[] { "resistor", "10k", "10kohm", "axial", "ohm", "color bands", "carbon film", "through hole" }),

        new Product("PRD-R003", "470 Ohm Resistor", "Resistors", 0.05m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=470+Ohm+Resistor",
            new[] { "resistor", "470", "470ohm", "axial", "ohm", "color bands", "carbon film", "through hole" }),

        new Product("PRD-R004", "100 Ohm Resistor", "Resistors", 0.05m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=100+Ohm+Resistor",
            new[] { "resistor", "100", "100ohm", "axial", "ohm", "color bands", "carbon film", "through hole" }),

        new Product("PRD-R005", "10K Potentiometer", "Resistors", 0.75m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=10K+Potentiometer",
            new[] { "potentiometer", "variable resistor", "10k", "knob", "pot", "trimpot", "rotary", "adjustable" }),

        new Product("PRD-R006", "1M Ohm Resistor", "Resistors", 0.05m,
            "https://via.placeholder.com/400x300/0d1117/ffaa00?text=1M+Ohm+Resistor",
            new[] { "resistor", "1m", "1mohm", "axial", "ohm", "color bands", "carbon film", "through hole" }),

        // ── Capacitors ───────────────────────────────────────────────────────
        new Product("PRD-C001", "100uF Electrolytic Capacitor", "Capacitors", 0.15m,
            "https://via.placeholder.com/400x300/0d1117/ff4488?text=100uF+Electrolytic",
            new[] { "capacitor", "electrolytic", "100uf", "polarized", "cylindrical", "aluminum", "filter", "smoothing" }),

        new Product("PRD-C002", "10uF Electrolytic Capacitor", "Capacitors", 0.12m,
            "https://via.placeholder.com/400x300/0d1117/ff4488?text=10uF+Electrolytic",
            new[] { "capacitor", "electrolytic", "10uf", "polarized", "cylindrical", "aluminum", "coupling" }),

        new Product("PRD-C003", "100nF Ceramic Capacitor", "Capacitors", 0.08m,
            "https://via.placeholder.com/400x300/0d1117/ff4488?text=100nF+Ceramic",
            new[] { "capacitor", "ceramic", "100nf", "disc", "bypass", "decoupling", "non-polarized", "0.1uf" }),

        new Product("PRD-C004", "470uF Electrolytic Capacitor", "Capacitors", 0.25m,
            "https://via.placeholder.com/400x300/0d1117/ff4488?text=470uF+Electrolytic",
            new[] { "capacitor", "electrolytic", "470uf", "polarized", "cylindrical", "filter", "power supply" }),

        new Product("PRD-C005", "22pF Ceramic Capacitor", "Capacitors", 0.08m,
            "https://via.placeholder.com/400x300/0d1117/ff4488?text=22pF+Ceramic",
            new[] { "capacitor", "ceramic", "22pf", "disc", "crystal load", "non-polarized", "high frequency" }),

        // ── Diodes ───────────────────────────────────────────────────────────
        new Product("PRD-D001", "1N4007 Rectifier Diode", "Diodes", 0.10m,
            "https://via.placeholder.com/400x300/0d1117/aa44ff?text=1N4007+Rectifier",
            new[] { "diode", "rectifier", "1n4007", "axial", "power diode", "do41", "ac to dc", "1000v" }),

        new Product("PRD-D002", "1N4148 Signal Diode", "Diodes", 0.08m,
            "https://via.placeholder.com/400x300/0d1117/aa44ff?text=1N4148+Signal",
            new[] { "diode", "signal diode", "1n4148", "axial", "fast switching", "do35", "small diode" }),

        new Product("PRD-D003", "Red LED 5mm", "Diodes", 0.15m,
            "https://via.placeholder.com/400x300/0d1117/ff2200?text=Red+LED+5mm",
            new[] { "led", "diode", "red led", "5mm led", "light emitting diode", "indicator", "through hole", "red" }),

        new Product("PRD-D004", "Green LED 5mm", "Diodes", 0.15m,
            "https://via.placeholder.com/400x300/0d1117/00ff44?text=Green+LED+5mm",
            new[] { "led", "diode", "green led", "5mm led", "light emitting diode", "indicator", "through hole", "green" }),

        new Product("PRD-D005", "Zener Diode 5.1V", "Diodes", 0.12m,
            "https://via.placeholder.com/400x300/0d1117/aa44ff?text=Zener+5.1V",
            new[] { "zener diode", "diode", "5.1v", "voltage regulator", "voltage reference", "do35", "protection" }),

        new Product("PRD-D006", "Blue LED 5mm", "Diodes", 0.18m,
            "https://via.placeholder.com/400x300/0d1117/4488ff?text=Blue+LED+5mm",
            new[] { "led", "diode", "blue led", "5mm led", "light emitting diode", "indicator", "through hole", "blue" }),

        // ── PCB ──────────────────────────────────────────────────────────────
        new Product("PRD-PCB001", "Half-Size Breadboard", "PCB", 2.99m,
            "https://via.placeholder.com/400x300/0d1117/00ffcc?text=Half+Size+Breadboard",
            new[] { "breadboard", "pcb", "prototyping", "solderless", "white breadboard", "half size", "400 tie", "prototype board" }),

        new Product("PRD-PCB002", "Full-Size Breadboard", "PCB", 4.99m,
            "https://via.placeholder.com/400x300/0d1117/00ffcc?text=Full+Size+Breadboard",
            new[] { "breadboard", "pcb", "prototyping", "solderless", "white breadboard", "full size", "830 tie", "prototype board" }),

        new Product("PRD-PCB003", "Universal Prototype PCB", "PCB", 1.20m,
            "https://via.placeholder.com/400x300/0d1117/00ffcc?text=Prototype+PCB",
            new[] { "pcb", "prototype pcb", "perfboard", "perf board", "single sided", "through hole", "diy pcb", "green board" }),

        new Product("PRD-PCB004", "Stripboard / Veroboard", "PCB", 1.50m,
            "https://via.placeholder.com/400x300/0d1117/00ffcc?text=Stripboard+Veroboard",
            new[] { "stripboard", "veroboard", "pcb", "copper strip", "prototype", "through hole", "diy", "single sided" }),

        new Product("PRD-PCB005", "Arduino Uno R3", "PCB", 9.99m,
            "https://via.placeholder.com/400x300/0d1117/00ffcc?text=Arduino+Uno+R3",
            new[] { "arduino", "pcb", "microcontroller board", "arduino uno", "development board", "atmega328", "diy", "prototype" }),
    };

    // ── Vision Detection Categories ───────────────────────────────────────
    public static readonly List<VisionScenario> VisionScenarios = new()
    {
        // ── ICs ─────────────────────────────────────────
        new("ic",               0.92, "Integrated Circuit (Generic)",
            new[] { "ic", "chip", "dip", "smd" }),

        new("timer ic",         0.91, "Timer IC (NE555)",
            new[] { "ne555", "timer", "555 timer", "ic" }),

        new("opamp ic",         0.90, "Operational Amplifier IC",
            new[] { "opamp", "lm741", "analog", "ic" }),

        new("microcontroller",  0.93, "Microcontroller IC",
            new[] { "microcontroller", "arduino", "atmega", "avr" }),

        new("motor driver ic",  0.89, "Motor Driver IC",
            new[] { "motor driver", "l293d", "driver ic", "ic" }),

        new("voltage regulator",0.88, "Voltage Regulator IC",
            new[] { "voltage regulator", "lm7805", "5v", "ic" }),

        new("logic ic",         0.87, "Logic / Counter IC",
            new[] { "counter", "cd4017", "cmos", "logic ic" }),

        // ── Transistors ─────────────────────────────────
        new("transistor",       0.90, "Transistor (Generic)",
            new[] { "transistor", "bjt", "3 pin", "to92" }),

        new("npn transistor",   0.91, "NPN Transistor",
            new[] { "npn", "bc547", "2n2222", "transistor" }),

        new("pnp transistor",   0.89, "PNP Transistor",
            new[] { "pnp", "bc557", "transistor" }),

        new("mosfet",           0.92, "MOSFET Transistor",
            new[] { "mosfet", "irf540", "power transistor", "to220" }),

        // ── Resistors ───────────────────────────────────
        new("resistor",         0.92, "Resistor (Generic)",
            new[] { "resistor", "ohm", "axial", "color bands" }),

        new("fixed resistor",   0.90, "Fixed Resistor",
            new[] { "resistor", "fixed", "1k", "10k" }),

        new("potentiometer",    0.88, "Variable Resistor (Potentiometer)",
            new[] { "potentiometer", "variable resistor", "knob" }),

        // ── Capacitors ──────────────────────────────────
       new("capacitor", 0.89, "Capacitor (Generic)",
    new[] { "capacitor", "filter", "passive", "polarized" }),

        new("electrolytic cap", 0.91, "Electrolytic Capacitor",
            new[] { "electrolytic", "polarized", "cylindrical", "capacitor" }),

        new("ceramic cap",      0.90, "Ceramic Capacitor",
            new[] { "ceramic", "disc", "capacitor", "non-polarized" }),

        // ── Diodes ─────────────────────────────────────
        new("diode",            0.91, "Diode (Generic)",
            new[] { "diode", "rectifier", "axial", "signal" }),

        new("rectifier diode",  0.90, "Rectifier Diode",
            new[] { "1n4007", "rectifier", "power diode", "diode" }),

        new("signal diode",     0.89, "Signal Diode",
            new[] { "1n4148", "fast switching", "diode", "small diode" }),

        new("led",              0.92, "LED (Light Emitting Diode)",
            new[] { "led", "light", "5mm led", "indicator" }),

        new("zener diode",      0.88, "Zener Diode",
            new[] { "zener diode", "voltage regulator", "diode" }),

        // ── PCB ────────────────────────────────────────
        new("breadboard",       0.91, "Breadboard",
            new[] { "breadboard", "prototyping", "solderless", "pcb" }),

        new("pcb",              0.90, "Printed Circuit Board",
            new[] { "pcb", "circuit board", "prototype pcb", "green board" }),

        new("stripboard",       0.88, "Stripboard / Veroboard",
            new[] { "stripboard", "veroboard", "copper strip", "pcb" }),

        new("arduino",          0.93, "Arduino Development Board",
            new[] { "arduino", "microcontroller board", "arduino uno", "development board" }),
    };

    // ── Suggestion Categories ─────────────────────────────────────────────
    public static readonly string[] SuggestionCategories =
        new[] { "ICs", "Transistors", "Resistors", "Capacitors", "Diodes", "PCB" };
}

// ── Models ───────────────────────────────────────────────────────────────
public record Product(
    string Id,
    string Name,
    string Category,
    decimal Price,
    string ImageUrl,
    string[] Tags
);

public record VisionScenario(
    string Label,
    double Confidence,
    string Description,
    string[] SearchTags
);
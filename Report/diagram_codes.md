# DIAGRAM CODES BACKUP

This document stores the complete source code of all diagrams (including Mermaid code for Markdown and TikZ code for LaTeX) used in the Pawra project. You can copy these codes directly to edit them when necessary.

---

## 1. Use Case Diagram

### Mermaid Code
```mermaid
flowchart LR
    Player((Player))
    System((Automated System))

    subgraph Gameplay_UseCases [Gameplay Use Cases]
        UC1(Move)
        UC2(Sprint)
        UC3(Sleep)
        UC4(Interact)
        UC5(Plant Crop)
        UC6(Harvest)
        UC7(Sell Item)
        
        UC8(Update Time)
        UC9(Change Weather)
        UC10(Change Season)
        UC11(Update Light)
    end

    Player --> UC1
    Player --> UC2
    Player --> UC3
    Player --> UC4
    Player --> UC5
    Player --> UC6
    Player --> UC7

    System --> UC8
    System --> UC9
    System --> UC10
    System --> UC11

    UC2 -.->|requires| UC1
    UC5 -.->|extends| UC4
    UC6 -.->|extends| UC4
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=1.5cm, >=Stealth]
    % Actors
    \node (player) [actor, label=above:Player] {};
    \draw (player.south) -- ++(0,-0.8) coordinate(hip) -- ++(-0.3,-0.6);
    \draw (hip) -- ++(0.3,-0.6);
    \draw (player.south) ++(0,-0.3) -- ++(-0.5,0.2);
    \draw (player.south) ++(0,-0.3) -- ++(0.5,0.2);
    
    \node (system) [right=8cm of player, actor, label=above:System] {};
    \draw (system.south) -- ++(0,-0.8) coordinate(ship) -- ++(-0.3,-0.6);
    \draw (ship) -- ++(0.3,-0.6);
    \draw (system.south) ++(0,-0.3) -- ++(-0.5,0.2);
    \draw (system.south) ++(0,-0.3) -- ++(0.5,0.2);
    
    % Use Cases Left
    \node (uc_move) [draw, ellipse, fill=blue!5, minimum width=2.5cm, below left=0.5cm and 0.5cm of player] {Move};
    \node (uc_sprint) [draw, ellipse, fill=blue!5, minimum width=2.5cm, below=of uc_move] {Sprint};
    \node (uc_sleep) [draw, ellipse, fill=blue!5, minimum width=2.5cm, below=of uc_sprint] {Sleep};
    
    % Use Cases Right
    \node (uc_time) [draw, ellipse, fill=orange!5, minimum width=2.5cm, below right=0.5cm and 0.5cm of system] {Update Time};
    \node (uc_weather) [draw, ellipse, fill=orange!5, minimum width=2.5cm, below=of uc_time] {Change Weather};
    \node (uc_season) [draw, ellipse, fill=orange!5, minimum width=2.5cm, below=of uc_weather] {Change Season};
    
    % Actor lines
    \draw [->] (player.south) -- (uc_move);
    \draw [->] (player.south) -- (uc_sprint);
    \draw [->] (player.south) -- (uc_sleep);
    
    \draw [->] (system.south) -- (uc_time);
    \draw [->] (system.south) -- (uc_weather);
    \draw [->] (system.south) -- (uc_season);
    
    % Extend line
    \draw [dashed, ->] (uc_sprint) -- node[left, font=\scriptsize] {requires} (uc_move);
\end{tikzpicture}
```

---

## 2. Layered Architecture

### Mermaid Code
```mermaid
flowchart TD
    subgraph Presentation_Layer ["Presentation Layer"]
        UI["Game UI / HUD"]
        VFX_Render["VFX"]
        Input["Input Reader"]
    end

    subgraph Gameplay_Layer ["Gameplay / Business Layer"]
        VFX_Mgr["VFXManager"]
        
        subgraph Env_Mgr ["EnvironmentManager System"]
            Time["TimeManager"]
            Season["SeasonManager"]
            Weather["WeatherManager"]
        end
        
        subgraph Player_Mgr ["PlayerManager System"]
            Move["PlayerMoveControl"]
            Stamina["PlayerStaminaController"]
        end
    end

    subgraph Config_Layer ["Configuration / Data Layer"]
        subgraph SO_Data ["ScriptableObjects"]
            Static["Static Presets"]
            Active["Active Models"]
            Events["Event Assets"]
            Input_Config["Input Config"]
        end
    end

    subgraph Core_Layer ["Core / Infrastructure Layer"]
        FSM["FSM State Framework"]
        Event_System["Event-Driven Framework"]
        Singleton["Base Singleton"]
        Database["Database Framework"]
    end

    Presentation_Layer --> Gameplay_Layer
    Gameplay_Layer --> Config_Layer
    Config_Layer --> Core_Layer
```

---

## 3. Gameplay Layer

### Mermaid Code
```mermaid
flowchart TB
    subgraph Gameplay[Gameplay Layer]
        direction TB

        subgraph Env[Environment System]
            EnvMgr[EnviromentManager]
            TimeMgr[TimeManager]
            SeasonMgr[SeasonManager]
            WeatherMgr[WeatherManager]
            LightMgr[LightingManager]
        end

        subgraph Player[Player System]
            PlayerMgr[PlayerControlManager]
            MoveCtrl[PlayerMoveControl]
            StaminaCtrl[PlayerStaminaController]
        end

        subgraph VFX[VFX System]
            VFXMgr[VFXManager]
            WeatherVFX[WeatherVFXManager]
        end
    end

    EnvMgr --> TimeMgr
    EnvMgr --> SeasonMgr
    EnvMgr --> WeatherMgr
    PlayerMgr --> MoveCtrl
    PlayerMgr --> StaminaCtrl
```

---

## 4. Asset Interaction Diagram

### Mermaid Code
```mermaid
flowchart LR
    subgraph Config_Layer [Configuration Layer]
        InputConfig[Input Config<br/>PlayerInputActions]
        StaticPresets[Static Presets<br/>PlayerMoveData, presets]
        ActiveModels[Active Models<br/>DateAndTimeSO, PlayerStamina]
        EventAssets[Event Assets<br/>TimeChanged, StaminaChanged]
    end

    subgraph Gameplay_Layer [Gameplay Layer]
        InputReader[Input Reader]
        Managers[Gameplay Managers / Controllers]
    end

    subgraph Presentation_Layer [Presentation Layer]
        UI[HUD UI]
    end

    InputConfig -->|Define controls| InputReader
    StaticPresets -->|Provide static parameters| Managers
    Managers -->|Update/Read data| ActiveModels
    Managers -->|Raise/Listen to events| EventAssets
    EventAssets -->|Transmit update events| UI
    EventAssets -->|Cross-module events| Managers
```

---

## 5. Database Flow Diagram

### Mermaid Code
```mermaid
flowchart TD
    subgraph Editor [1. Editor Configuration]
        SO[ScriptableObject Preset / T] -->|Drag and drop into dataList| DB[BaseDatabaseSO]
    end

    subgraph Init [2. Initialize]
        DB -->|Iterate GetKey| Dict[Dictionary Key, T - Runtime Cache]
    end

    subgraph Query [3. Runtime Query]
        Manager[Gameplay Manager] -->|TryGet key| Dict
        Dict -->|Return O1 config| Manager
    end

    style Editor fill:#fff2e6,stroke:#ffb366,stroke-width:2px
    style Init fill:#f9f2ec,stroke:#d9b38c,stroke-width:2px
    style Query fill:#e6ffe6,stroke:#80ff80,stroke-width:2px
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=1.5cm, >=Stealth,
    stepbox/.style={rectangle, draw=blue!50!black, fill=blue!5, rounded corners, text width=5.5cm, align=center, font=\small, minimum height=1.2cm},
    databox/.style={cylinder, draw=purple!80!black, fill=purple!10, shape border rotate=90, minimum width=2.8cm, minimum height=1.2cm, align=center, font=\small},
    actionbox/.style={rectangle, draw=green!60!black, fill=green!5, rounded corners, text width=4.5cm, align=center, font=\small, minimum height=1.2cm}
]
    % Steps
    \node (step1) [stepbox] {\textbf{Step 1: Editor Configuration} \\ Drag and drop ScriptableObjects (T) into raw list \texttt{List<T> dataList}};
    
    \node (step2) [stepbox, below=1cm of step1] {\textbf{Step 2: Initialize} \\ Iterate list, call \texttt{GetKey()} and save to \texttt{Dictionary<K, T>}};
    
    \node (step3) [stepbox, below=1cm of step2] {\textbf{Step 3: Runtime Query} \\ Manager calls \texttt{TryGet(key)} $\rightarrow$ Returns data directly from Dictionary};

    % Databases and Managers on the side
    \node (db_so) [databox, right=2cm of step1] {BaseDatabaseSO \\ (Asset file)};
    \node (dict_so) [draw=purple!80!black, fill=purple!5, rounded corners, right=2cm of step2, text width=3.5cm, align=center, font=\small] {Dictionary<K, T> \\ (Runtime Cache)};
    \node (manager) [actionbox, right=2cm of step3] {Gameplay Manager \\ (Request configuration)};

    % Arrows
    \draw [->, thick] (step1) -- (step2);
    \draw [->, thick] (step2) -- (step3);
    
    \draw [->, dashed, thick] (step1) -- (db_so);
    \draw [->, dashed, thick] (step2) -- (dict_so);
    \draw [->, dashed, thick] (step3) -- (manager);
    \draw [->, thick] (db_so) -- (dict_so);
    \draw [->, thick] (dict_so) -- (manager);
\end{tikzpicture}
```

---

## 6. FSM State Hierarchy Diagram

### Mermaid Code
```mermaid
classDiagram
    class BaseState {
        <<Abstract>>
        +List~StateTransition~ transitions
        +EnterState(BaseStateManager) void
        +ExitState(BaseStateManager) void
        +CheckTransitions(BaseStateManager) void
        #EvaluateCondition(BaseStateManager, string) bool
    }
    class StaticStateSO {
        <<Abstract>>
    }
    class ActiveStateSO {
        <<Abstract>>
        +UpdateState(BaseStateManager) void
        +FixedUpdateState(BaseStateManager) void
    }
    class BaseEventStateSO {
        <<Abstract>>
        +List~VoidEventTransition~ voidEventTransitions
        +EnterState(BaseStateManager) void
        +ExitState(BaseStateManager) void
    }
    class StaticEventStateSO {
        <<Abstract>>
    }
    class ActiveEventStateSO {
        <<Abstract>>
        +UpdateState(BaseStateManager) void
        +FixedUpdateState(BaseStateManager) void
    }

    BaseState <|-- StaticStateSO
    StaticStateSO <|-- ActiveStateSO
    BaseState <|-- BaseEventStateSO
    BaseEventStateSO <|-- StaticEventStateSO
    StaticEventStateSO <|-- ActiveEventStateSO
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=1.1cm, >=Stealth, 
    classnode/.style={rectangle, draw, fill=blue!10, text width=5cm, align=left, font=\scriptsize}]
    \node (base) [classnode] {\textbf{BaseState} \\ + transitions: List \\ + EnterState() \\ + ExitState() \\ + CheckTransitions()};
    
    % Non-Event States
    \node (static) [classnode, below left=0.8cm and -1.2cm of base] {\textbf{StaticStateSO}};
    \node (active) [classnode, below=of static] {\textbf{ActiveStateSO} \\ + UpdateState() \\ + FixedUpdateState()};
    
    % Event States
    \node (event) [classnode, below right=0.8cm and -1.2cm of base] {\textbf{BaseEventStateSO} \\ + voidEventTransitions: List \\ + EnterState() \\ + ExitState()};
    \node (static_ev) [classnode, below=of event] {\textbf{StaticEventStateSO}};
    \node (active_ev) [classnode, below=of static_ev] {\textbf{ActiveEventStateSO} \\ + UpdateState() \\ + FixedUpdateState()};
    
    \draw [->, thick] (static) -- (base);
    \draw [->, thick] (active) -- (static);
    \draw [->, thick] (event) -- (base);
    \draw [->, thick] (static_ev) -- (event);
    \draw [->, thick] (active_ev) -- (static_ev);
\end{tikzpicture}
```

---

## 7. Event Flow Diagram

### Mermaid Code
```mermaid
---
config:
  layout: dagre
---
flowchart TB
    TimeManager["TimeManager"] --> TimeEvent["TimeInfoParameterEventChannelSO"] & DayEvent["IntParameterEventChannelSO"]
    TimeEvent --> LightingManager["LightingManager"] & UI["UI / HUD & VFX"]
    DayEvent --> SeasonManager["SeasonManager"]
    SeasonManager -->  WeatherChanceEvent["WeatherChanceDataParameterEventChannelSO"] & SeasonEvent["SeasonDataParameterEventChannelSO"] 
    SeasonEvent --> TimeManager
    WeatherChanceEvent --> WeatherManager["WeatherManager"]
    WeatherManager --> WeatherEvent["StringParameterEventChannelSO"]
    WeatherEvent --> UI & WeatherVFX["WeatherVFXManager"] 
    PlayerMoveControl["PlayerMoveControl"] --> StaminaEvent["IntParameterEventChannelSO"]
    StaminaEvent --> PlayerStaminaController["PlayerStaminaController"]
    PlayerStaminaController --> StaminaChanged["IntParameterEventChannelSO"]
    StaminaChanged --> UI
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=1.2cm, >=Stealth, 
    every node/.style={font=\scriptsize}]
    
    % Nodes
    \node (time) [draw, fill=orange!10, rounded corners, minimum width=2.5cm] {TimeManager};
    \node (time_ev) [event, below=of time] {TimeInfoParameterEventChannelSO};
    \node (day_ev) [event, left=of time_ev] {IntParameterEventChannelSO};
    
    \node (light) [draw, fill=yellow!10, rounded corners, below=of time_ev] {LightingManager};
    \node (ui) [draw, fill=cyan!10, rounded corners, left=of light] {HUD UI / VFX};
    \node (season) [draw, fill=orange!10, rounded corners, left=of ui] {SeasonManager};
    
    % Connections
    \draw [->] (time) -- (time_ev);
    \draw [->] (time) -- (day_ev);
    \draw [->] (time_ev) -- (light);
    \draw [->] (time_ev) -- (ui);
    \draw [->] (day_ev) -- (season);
\end{tikzpicture}
```

---

## 8. Time Progression & Season Transition Sequence Diagram

### Mermaid Code
```mermaid
sequenceDiagram
    autonumber
    participant TimeMgr as TimeManager
    participant DateAndTime as DateAndTimeSO (Model)
    participant TimeEvent as TimeEventChannel (onTimeChanged)
    participant HourEvent as HourEventChannel (onHourChanged)
    participant DayEvent as DayEventChannel (onDayChanged)
    participant LightMgr as LightingManager
    participant WeatherMgr as WeatherManager
    participant SeasonMgr as SeasonManager
    participant SeasonEvent as SeasonEventChannel (onSeasonChanged)

    Note over TimeMgr: Every frame: Update() -> ShouldTick = True
    TimeMgr->>DateAndTime: Add 1 minute
    TimeMgr->>TimeEvent: RaiseEvent(currentTime)
    TimeEvent->>LightMgr: Call callback directly (Update sun targetAngle)
    
    Note over TimeMgr: If minutes reach 60
    TimeMgr->>DateAndTime: Reset minutes = 0, Add 1 hour
    TimeMgr->>HourEvent: RaiseEvent(currentHour)
    HourEvent->>WeatherMgr: Call callback directly (Decrease current weather duration)
    
    Note over TimeMgr: If hours reach 24
    TimeMgr->>DateAndTime: Reset hours = 0, Add 1 day
    TimeMgr->>DayEvent: RaiseEvent(currentDay)
    DayEvent->>SeasonMgr: Call callback directly (Update days passed)
    
    Note over SeasonMgr: If season end day reached (e.g. day 30)
    SeasonMgr->>SeasonEvent: RaiseEvent(nextSeason)
    SeasonEvent->>TimeMgr: Handle season change event
    TimeMgr->>DateAndTime: Reset day = 1 (Increment year +1 if year ends)
```

---

## 9. Weather State Diagram

### Mermaid Code
```mermaid
stateDiagram-v2
   [*] --> NormalWeather
   NormalWeather --> Rolling: Duration <= 1
   RainyWeather --> Rolling: Duration <= 1
   SnowyWeather --> Rolling: Duration <= 1
   StormyWeather --> Rolling: Duration <= 1
   HotWeather --> Rolling: Duration <= 1
   
   state Rolling <<choice>>
   Rolling --> NormalWeather: Random Roll (Normal Chance)
   Rolling --> RainyWeather: Random Roll (Rainy Chance)
   Rolling --> SnowyWeather: Random Roll (Snowy Chance)
   Rolling --> StormyWeather: Random Roll (Stormy Chance)
   Rolling --> HotWeather: Random Roll (Hot Chance)
```

---

## 10. Weather Transition Sequence Diagram

### Mermaid Code
```mermaid
sequenceDiagram
    autonumber
    participant TimeMgr as TimeManager
    participant HourEvent as HourEventChannel
    participant WeatherMgr as WeatherManager
    participant WeatherSO as WeatherSO (Model)
    participant NormalState as NormalWeatherStateSO
    participant RainyState as RainyWeatherStateSO
    participant WeatherEvent as WeatherEventChannel
    participant WeatherVFX as WeatherVFXManager
    participant HUD as HUD UI

    TimeMgr->>HourEvent: RaiseEvent() (Every game hour)
    HourEvent->>WeatherMgr: OnHourChanged()
    Note over WeatherMgr: duration <= 1
    WeatherMgr->>WeatherMgr: RollWeather() -> Choose RainyWeatherStateSO
    WeatherMgr->>WeatherSO: Update new Weather & Duration
    WeatherMgr->>WeatherMgr: Set IsSwitchState = True
    
    Note over WeatherMgr: Update() Next frame
    WeatherMgr->>NormalState: CheckTransitions()
    NormalState-->>WeatherMgr: Return transition to "RainyWeather"
    WeatherMgr->>NormalState: ExitState() (Set IsSwitchState = False)
    WeatherMgr->>WeatherMgr: Change currentState = RainyWeatherStateSO
    WeatherMgr->>RainyState: EnterState() (Call OnWeatherChanged)
    RainyState->>WeatherEvent: RaiseEvent("RainyWeather")
    WeatherEvent->>WeatherVFX: Enable rain particle, disable old particles
    WeatherEvent->>HUD: Change HUD weather icon
```

---

## 11. Season Cycle State Diagram

### Mermaid Code
```mermaid
stateDiagram-v2
    [*] --> SpringState
    SpringState --> SummerState: IsNextSeasonReady (Last day of Spring)
    SummerState --> AutumnState: IsNextSeasonReady (Last day of Summer)
    AutumnState --> WinterState: IsNextSeasonReady (Last day of Autumn)
    WinterState --> SpringState: IsNextSeasonReady (Last day of Winter)
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=2.2cm, >=Stealth]
    \node (spring) [state] {SpringState};
    \node (summer) [state, right=of spring] {SummerState};
    \node (autumn) [state, below=of summer] {AutumnState};
    \node (winter) [state, below=of spring] {WinterState};
    
    \draw [->, thick] (spring) -- node[above, font=\tiny] {IsNextSeasonReady} (summer);
    \draw [->, thick] (summer) -- node[right, font=\tiny] {IsNextSeasonReady} (autumn);
    \draw [->, thick] (autumn) -- node[below, font=\tiny] {IsNextSeasonReady} (winter);
    \draw [->, thick] (winter) -- node[left, font=\tiny] {IsNextSeasonReady} (spring);
\end{tikzpicture}
```

---

## 12. Lighting Parameter Interpolation Flow Diagram

### Mermaid Code
```mermaid
flowchart TD
    TimeInfo[TimeInfo: Hour, Minute] -->|Calculate angle| TargetAngle[targetAngle \(\theta\)]
    TargetAngle -->|Slerp| SunTransform[Sun Transform Rotation]
    SunTransform -->|eulerAngles.x| AngleX[Angle X \(\theta_{EulerX}\)]
    AngleX -->|Mathf.Sin & Clamp01| T[Normalized factor t \in [0, 1]]

    subgraph Evaluation [LightingSO - Interpolate by t]
        T -->|Evaluate| AmbientCurve[Ambient Color Curve]
        T -->|Evaluate| FogColorCurve[Fog Color Curve]
        T -->|Evaluate| FogDensityCurve[Fog Density Curve]
        T -->|Evaluate| DirColorCurve[Directional Color Curve]
        T -->|Evaluate| DirIntensityCurve[Directional Intensity Curve]
    end

    AmbientCurve -->|Assign| Ambient[RenderSettings.ambientLight]
    FogColorCurve -->|Assign| FogColor[RenderSettings.fogColor]
    FogDensityCurve -->|Assign| FogDensity[RenderSettings.fogDensity]
    DirColorCurve -->|Assign| DirColor[directionalLight.color]
    DirIntensityCurve -->|Assign| DirIntensity[directionalLight.intensity]
```

### TikZ Code (LaTeX)
```latex
\begin{tikzpicture}[node distance=1.5cm, >=Stealth, 
    block/.style={rectangle, draw=blue!10, minimum width=2cm, minimum height=0.8cm, align=center, font=\scriptsize}]
    
    \node (time) [block] {TimeInfo\\(Hour, Minute)};
    \node (angle) [block, right=of time] {targetAngle\\$\theta$};
    \node (rot) [block, right=of angle] {Sun Rotation\\eulerAngles.x};
    \node (t) [block, right=of rot] {Normalized factor\\$t \in [0, 1]$};
    
    \node (render) [block, below=of t, fill=green!10, yshift=-0.5cm] {RenderSettings\\Ambient, Fog};
    \node (sun) [block, left=of render, fill=green!10, xshift=-1cm] {directionalLight\\Color, Intensity};
    
    \draw [->, thick] (time) -- (angle);
    \draw [->, thick] (angle) -- (rot);
    \draw [->, thick] (rot) -- (t);
    \draw [->, thick] (t) -- (render);
    \draw [->, thick] (t) -- (sun);
\end{tikzpicture}
```

---

## 13. Player Movement State Diagram

### Mermaid Code
```mermaid
stateDiagram-v2
    [*] --> IdlePlayerState
    
    IdlePlayerState --> WalkingPlayerState: IsWalking (MoveInput != 0)
    WalkingPlayerState --> IdlePlayerState: IsIdle (MoveInput == 0)
    
    WalkingPlayerState --> SprintingPlayerState: IsSprinting (CanSprint && MoveInput != 0 && Stamina >= Cost)
    SprintingPlayerState --> IdlePlayerState: IsIdle (MoveInput == 0)
    SprintingPlayerState --> WalkingPlayerState: IsWalking (!CanSprint || Stamina < Cost)
```

---

## 14. Sprint & Stamina Sequence Diagram

### Mermaid Code
```mermaid
sequenceDiagram
    autonumber
    actor Player as Player
    participant MoveCtrl as PlayerMoveControl
    participant SprintState as SprintingPlayerStateSO
    participant DecStamina as IntEventChannel (Decrease)
    participant StaminaCtrl as PlayerStaminaController
    participant StaminaSO as PlayerStaminaSO (Model)
    participant StaminaChanged as IntEventChannel (Changed)
    participant HUD as HUD UI (View)

    Player->>MoveCtrl: Press and hold Shift + Move
    Note over MoveCtrl: CanSprint && Stamina >= Cost
    MoveCtrl->>SprintState: EnterState()
    loop Every staminaTickInterval cycle
        SprintState->>SprintState: UpdateState() (ShouldTick)
        SprintState->>DecStamina: RaiseEvent(-staminaCost)
        DecStamina->>StaminaCtrl: Call registered Callback directly (ChangeStamina)
        StaminaCtrl->>StaminaSO: Decrease current stamina
        StaminaCtrl->>StaminaChanged: RaiseEvent(newStamina)
        StaminaChanged->>HUD: Receive update display event
        StaminaChanged->>MoveCtrl: Update current CurrentStamina
        HUD->>HUD: Update stamina bar Slider
    end
    Note over MoveCtrl: If CurrentStamina < Cost
    Note over MoveCtrl: EvaluateCondition("IsWalking") = True
    MoveCtrl->>SprintState: ExitState()
    MoveCtrl->>WalkingState: SwitchState("Walking")
```

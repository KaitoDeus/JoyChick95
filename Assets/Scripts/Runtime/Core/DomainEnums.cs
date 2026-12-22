namespace JoyChick95
{
    public enum Department
    {
        Counter,
        Dining,
        Kitchen,
        Management
    }

    public enum StationCode
    {
        CA1,
        CA2,
        TakeHome,
        Soda,
        CC,
        CP,
        DiningGround,
        DiningUpper,
        Pantry,
        Fryman,
        BackUp,
        RiceBurger,
        Fries,
        PC
    }

    public enum DailyDutyType
    {
        None,
        PartyDecor,
        SecondTC,
        Mascot
    }

    public enum MenuItemType
    {
        Crispy95,
        SunnyPasta,
        ChickRiceBurger,
        FriesSoda
    }

    public enum FloorZoneId
    {
        Floor1 = 0,
        Kitchen = 1,
        Floor2 = 2,
        DryStorage = 3,
        PartyRoom = 4
    }

    public enum TableState
    {
        Ready,
        Occupied,
        Dirty,
        Reserved
    }

    public enum FryerState
    {
        Empty,
        Breaded,
        Frying,
        TossPrompt,
        Ready,
        Burnt
    }

    public enum CustomerState
    {
        Entering,
        QueuingAtCounter,
        WaitingOrder,
        WalkingToSeat,
        Eating,
        Leaving,
        AngryWalkout
    }

    public enum ShiftPhase
    {
        NotStarted,
        OpeningPrep,
        ActiveService,
        ClosingSummary
    }

    public enum StoreEventType
    {
        None,
        PeakRush,
        SaigonRain,
        SurpriseAudit,
        KidsParty
    }

    public enum KeyActionId
    {
        MoveUp,
        MoveDown,
        MoveLeft,
        MoveRight,
        Interact,
        Pause
    }

    public enum FacingDir
    {
        Down,
        Right,
        Up,
        Left
    }

    public enum HeldItemType
    {
        None,
        RawChickenFIFO,
        BreadedChicken,
        CookedChicken,
        ExpiredWaste,
        BurntWaste,
        SunnyPasta,
        ChickRiceBurger,
        GoldenFries,
        ColdDrink,
        AssembledTray,
        TakeHomeBag,
        DrySuppliesFIFO,
        DirtyTray
    }
}

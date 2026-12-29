namespace MareDosSinos {
public static class Edition {
#if POENTE15
    public static readonly int Level=15;
#elif POENTE16
    public static readonly int Level=16;
#elif POENTE17
    public static readonly int Level=17;
#elif POENTE18
    public static readonly int Level=18;
#elif POENTE19
    public static readonly int Level=19;
#else
    public static readonly int Level=300;
#endif
    public static string Number=>Level==300?"2.31":"0."+Level;
}
}

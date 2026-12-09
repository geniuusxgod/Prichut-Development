namespace Prichut.Resort
{
    // Spatna vazba podla typu potreby (PRIH-56): ta ista situacia znie pri izbach inak nez pri baroch.
    public static class NeedTexts
    {
        public static string Smooth(NeedId need)
        {
            switch (need)
            {
                case NeedId.Rooms: return "Check-in at Reception went smoothly.";
                case NeedId.Drinks: return "Drinks at the Beach Bar came fast.";
                case NeedId.Food: return "Nobody waited long for a table.";
                case NeedId.Relax: return "Loungers at the Pool were always free.";
                default: return "Ocean View guests settled in right away.";
            }
        }

        public static string NoWorker(NeedId need)
        {
            string building = ResortCatalog.BuildingName(ResortCatalog.BuildingOf(need));
            switch (need)
            {
                case NeedId.Rooms: return "Guests queued for check-in while " + building + " had no Worker. Moving one there is free.";
                case NeedId.Drinks: return "The bar had no Worker when the drinks queue grew. Moving one there is free.";
                case NeedId.Food: return "The kitchen had no Worker while tables were waiting. Moving one there is free.";
                case NeedId.Relax: return "The Pool had no Worker while guests waited for loungers. Moving one there is free.";
                default: return "Premium guests waited for their bungalow without a Worker. Moving one there is free.";
            }
        }

        public static string TooSmall(NeedId need)
        {
            switch (need)
            {
                case NeedId.Rooms: return "Reception ran out of rooms. More rooms would help.";
                case NeedId.Drinks: return "The Beach Bar counter was full. More seats would help.";
                case NeedId.Food: return "Every table at the Restaurant was taken. More tables would help.";
                case NeedId.Relax: return "All loungers at the Pool were busy. More loungers would help.";
                default: return "All bungalows were taken. More bungalows would help.";
            }
        }
    }
}

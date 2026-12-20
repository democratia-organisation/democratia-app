namespace com.koyok.democratia.UI.groupe
{
    public static class GroupeRoute
    {
        public static void Routes()
        {
            Routing.RegisterRoute($"{nameof(GroupePage)}", typeof(GroupePage));
            Routing.RegisterRoute($"{nameof(Membre)}", typeof(Membre));
            Routing.RegisterRoute($"{nameof(NouvelleProposition)}", typeof(NouvelleProposition));
            Routing.RegisterRoute($"{nameof(ParametrePage)}", typeof(ParametrePage));
            Routing.RegisterRoute($"{nameof(DecideurPage)}", typeof(DecideurPage));
            Routing.RegisterRoute($"{nameof(PropositionPage)}", typeof(PropositionPage));
            Routing.RegisterRoute($"{nameof(NotificationPage)}", typeof(NotificationPage));
        }
    }
}

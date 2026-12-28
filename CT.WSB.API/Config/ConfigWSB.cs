using CT.WSB.API.Config;
using Soneta.Business;
using Soneta.Config;
using Soneta.Kasa;
using Soneta.Magazyny;
using System.Linq;

[assembly: Worker(typeof(ConfigWSB))]
namespace CT.WSB.API.Config
{
    public class ConfigWSB
    {
        [Context]
        public Session Session { get; set; }

        public string DefinicjaFaktury
        {
            get { return GetValue("DefinicjaFaktury", "FV"); }
            set { SetValue("DefinicjaFaktury", value, AttributeType._string); }
        }

        public string DefinicjaFakturyTerminowej
        {
            get { return GetValue("DefinicjaFakturyTerminowej", ""); }
            set { SetValue("DefinicjaFakturyTerminowej", value, AttributeType._string); }
        }

        public string DefinicjaParagonu
        {
            get { return GetValue("DefinicjaParagonu", "PAR"); }
            set { SetValue("DefinicjaParagonu", value, AttributeType._string); }
        }

        public string Magazyn
        {
            get { return GetValue("Magazyn", "F"); }
            set { SetValue("Magazyn", value, AttributeType._string); }

        }
        public string Ewidencja
        {
            get { return GetValue("Ewidencja", "R-k bieżący"); }
            set { SetValue("Ewidencja", value, AttributeType._string); }
        }
        public string RachunekTerminowy
        {
            get { return GetValue("RachunekTerminowy", ""); }
            set { SetValue("RachunekTerminowy", value, AttributeType._string); }
        }
        public string[] GetListRachunekTerminowy()
        {
            return Session.GetKasa().EwidencjeSP.WgNazwy.Select(m => m.Nazwa).ToArray();
        }
        public string KodKontrahenta
        {
            get { return GetValue("KodKontrahenta", "00063"); }
            set { SetValue("KodKontrahenta", value, AttributeType._string); }
        }
        public string KodOdbiorcy
        {
            get { return GetValue("KodOdbiorcy", "00063"); }
            set { SetValue("KodOdbiorcy", value, AttributeType._string); }
        }

        public string SymbolDrukarkiFiskalnej
        {
            get { return GetValue("SymbolDrukarkiFiskalnej", "INT"); }
            set { SetValue("SymbolDrukarkiFiskalnej", value, AttributeType._string); }
        }

        public string DomyslnySymbolOA
        {
            get { return GetValue("DomyslnySymbolOA", ""); }
            set { SetValue("DomyslnySymbolOA", value, AttributeType._string); }
        }

        public string DomyslnyWymiarOA
        {
            get { return GetValue("DomyslnyWymiarOA", ""); }
            set { SetValue("DomyslnyWymiarOA", value, AttributeType._string); }
        }

        public string[] GetListMagazyn()
        {
            return Session.GetMagazyny().Magazyny.WgSymbol.Select(m => m.Symbol).ToArray();
        }
        public string[] GetListEwidencja()
        {
            return Session.GetKasa().EwidencjeSP.WgNazwy.Select(m => m.Nazwa).ToArray();
        }

        #region CONFIG METHODS
        private void SetValue<T>(string name, T value, AttributeType type) => SetValue(Session, name, value, type);
        private T GetValue<T>(string name, T def) => GetValue(Session, name, def);

        public static void SetValue<T>(Session session, string name, T value, AttributeType type)
        {
            using var t = session.Logout(true);
            var cfgManager = new CfgManager(session);

            var node1 = cfgManager.Root.FindSubNode("CT", false)
                        ?? cfgManager.Root.AddNode("CT", CfgNodeType.Node);

            var node2 = node1.FindSubNode("WebAPI", false) ?? node1.AddNode("WebAPI", CfgNodeType.Leaf);

            var attr = node2.FindAttribute(name, false);
            if (attr == null)
                node2.AddAttribute(name, type, value);
            else
                attr.Value = value;

            t.CommitUI();
        }

        public static T GetValue<T>(Session session, string name, T def)
        {
            var cfgManager = new CfgManager(session);
            var node1 = cfgManager.Root.FindSubNode("CT", false);
            if (node1 == null)
                return def;
            var node2 = node1.FindSubNode("WebAPI", false);
            if (node2 == null)
                return def;
            var attr = node2.FindAttribute(name, false);
            if (attr == null || attr.Value == null)
                return def;
            return (T)attr.Value;
        }
        #endregion
    }
}

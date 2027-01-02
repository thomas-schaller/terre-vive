using TerreVive.Domain;

namespace TerreVive.Application;

// Pixel UI for the playable prototype; state comes from the domain.
public static class PrototypeUi
{
    public const int HudWidth = 360;
    public const int HudHeight = 200;
    public const int PanelWidth = 440;
    public const int PanelHeight = 390;
    public static readonly string[] EquipmentSlots =
        ["TETE", "TORSE", "JAMBES", "PIEDS", "MAIN PRINCIPALE", "MAIN SECONDAIRE"];

    public static byte[] RenderHud(PrototypeSession session, int? inspected = null)
    {
        var pixels = Background(HudWidth, HudHeight);
        var actor = session.Gameplay.Actor(0);
        Text(pixels, HudWidth, HudHeight, session.PlayerDead ? "MORT - F9 OU F8" : session.Message, 12, 8);
        Text(pixels, HudWidth, HudHeight, "SANTE", 12, 30);
        Text(pixels, HudWidth, HudHeight, "ENDURANCE", 12, 52);
        Fill(pixels, HudWidth, 144, 30, 200, 14, new(46, 55, 50));
        Fill(pixels, HudWidth, 144, 30, actor.Health * 2, 14, new(113, 178, 104));
        Fill(pixels, HudWidth, 144, 52, 200, 14, new(46, 55, 50));
        Fill(pixels, HudWidth, 144, 52, actor.Stamina * 2, 14, new(207, 183, 92));
        Fill(pixels, HudWidth, 12, 78, 150, 26, new(49, 73, 62));
        Fill(pixels, HudWidth, 172, 78, 176, 26, new(49, 73, 62));
        Text(pixels, HudWidth, HudHeight, "M CARTE", 20, 84);
        Text(pixels, HudWidth, HudHeight, "I INVENTAIRE", 180, 84);
        Text(pixels, HudWidth, HudHeight, "E EXTRAIRE F ATTAQUER", 12, 112);
        Text(pixels, HudWidth, HudHeight, "G RAMASSER B BOUCLIER", 12, 128);
        if (inspected is int id && id != 0 && session.World.Characters.ContainsKey(id))
        {
            var npc = session.Gameplay.Actor(id);
            var intent = session.NpcIntentFor(id) switch
            {
                NpcIntent.Sleep => "SOMMEIL", NpcIntent.Defend => "DEFENSE", NpcIntent.Gather => "COLLECTE",
                NpcIntent.Rest => "REPOS", NpcIntent.Flee => "FUITE", NpcIntent.Deliver => "LIVRAISON", _ => "EXPLORATION"
            };
            Text(pixels,HudWidth,HudHeight,$"PNJ {id} {intent}",12,145);
            Text(pixels,HudWidth,HudHeight,$"S {npc.Health} E {npc.Stamina} F {npc.Energy}",12,163);
        }
        else
        {
            Text(pixels,HudWidth,HudHeight,"R + FLECHES PIVOTER",12,145);
            Text(pixels,HudWidth,HudHeight,"SHIFT COURSE H SOIN",12,163);
        }
        Text(pixels,HudWidth,HudHeight,"C COMMUNAUTES F5 F9 SAVE",12,182);
        return pixels;
    }

    public static byte[] RenderPanel(PrototypeScreen screen, PrototypeSession session, int selected = 0)
    {
        var world = session.World;
        var pixels = Background(PanelWidth, PanelHeight);
        Fill(pixels, PanelWidth, 300, 10, 128, 28, new(49, 73, 62));
        Text(pixels, PanelWidth, PanelHeight, "FERMER", 314, 17);
        if (screen == PrototypeScreen.Map)
        {
            Text(pixels, PanelWidth, PanelHeight, "CARTE LOCALE", 12, 16);
            var map = PrototypeMap.Render(world);
            for (int y = 0; y < PrototypeMap.Size; y++)
                Array.Copy(map, y * PrototypeMap.Size * 4, pixels,
                    ((44 + y) * PanelWidth + 12) * 4, PrototypeMap.Size * 4);
            var colours = new[] { PrototypeTerrain.MapColor(TerrainType.Grass),
                PrototypeTerrain.MapColor(TerrainType.Forest), PrototypeTerrain.MapColor(TerrainType.Rock),
                PrototypeTerrain.MapColor(TerrainType.Water), new Rgb(100, 188, 255), new Rgb(222, 90, 75), new Rgb(222,178,81) };
            string[] labels = ["HERBE", "FORET", "ROCHE", "EAU", "JOUEUR", "PNJ", "BATIMENT"];
            for (int i = 0; i < labels.Length; i++)
            {
                Fill(pixels, PanelWidth, 268, 48 + i * 27, 12, 12, colours[i]);
                Text(pixels, PanelWidth, PanelHeight, labels[i], 288, 48 + i * 27);
            }
            Text(pixels, PanelWidth, PanelHeight, $"X {world.Position.X} Y {world.Position.Y}", 12, 300);
        }
        else if (screen==PrototypeScreen.Communities)
        {
            Text(pixels,PanelWidth,PanelHeight,"COMMUNAUTES",12,16);
            int i=0;
            foreach (var community in session.Communities.All.Take(3))
            {
                int y=50+i++*108;
                Fill(pixels,PanelWidth,12,y,416,100,new(40,51,46));
                var kind=community.Kind==CommunityKind.Village ? "VILLAGE" : "CAMP";
                Text(pixels,PanelWidth,PanelHeight,$"{community.Id} {kind} FACTION {community.FactionId}",20,y+6);
                Text(pixels,PanelWidth,PanelHeight,community.IsActive ? $"PNJ {community.Members.Count} CHEF {community.LeaderId}" : "ABANDONNE",20,y+26);
                Text(pixels,PanelWidth,PanelHeight,$"X {community.Building.X} Y {community.Building.Y}",20,y+46);
                Text(pixels,PanelWidth,PanelHeight,$"BOIS {community.Stock(ItemKind.Wood)} PIERRE {community.Stock(ItemKind.Stone)}",20,y+66);
                Text(pixels,PanelWidth,PanelHeight,$"COFFRE {community.StockWeight}/{community.StockCapacity}",20,y+83);
            }
            if (i==0) Text(pixels,PanelWidth,PanelHeight,"AUCUNE COMMUNAUTE",12,54);
        }
        else
        {
            var bag = session.Gameplay.Actor(0).Inventory;
            Text(pixels, PanelWidth, PanelHeight, "INVENTAIRE", 12, 16);
            Text(pixels, PanelWidth, PanelHeight, $"POIDS {bag.Weight}/{bag.Capacity}", 12, 44);
            string[] names = ["BOIS","PIERRE","HACHE","PIOCHE","EPEE","BOUCLIER","BANDAGE"];
            foreach (var item in Enum.GetValues<ItemKind>())
            {
                int i = (int)item;
                Fill(pixels, PanelWidth, 12, 70 + i * 27, 416, 24,
                    i == selected ? new(73,95,71) : new(40,51,46));
                Text(pixels, PanelWidth, PanelHeight, $"{i+1} {names[i]}", 20, 75 + i*27);
                Text(pixels, PanelWidth, PanelHeight, bag.MainHand == item || item == ItemKind.Shield && bag.ShieldEquipped ? "EQUIPE" : "-", 240, 75+i*27);
                Text(pixels, PanelWidth, PanelHeight, bag.Count(item).ToString(), 374, 75+i*27);
            }
            Text(pixels, PanelWidth, PanelHeight, $"OUTIL {bag.MainIntegrity} BOUCLIER {bag.ShieldIntegrity}", 12, 267);
            Text(pixels, PanelWidth, PanelHeight, "TETE TORSE JAMBES PIEDS VIDES", 12, 290);
            Text(pixels, PanelWidth, PanelHeight, "ENTREE EQUIPER U RETIRER", 12, 315);
            Text(pixels, PanelWidth, PanelHeight, "D DEPOSER - 1 A 7 CHOISIR", 12, 337);
            Text(pixels, PanelWidth, PanelHeight, "H BANDAGE HORS INVENTAIRE", 12, 360);
        }
        return pixels;
    }

    private static byte[] Background(int width, int height)
    {
        var pixels = new byte[width * height * 4];
        Fill(pixels, width, 0, 0, width, height, new(23, 31, 29));
        return pixels;
    }

    private static void Fill(byte[] pixels, int width, int x, int y, int w, int h, Rgb color)
    {
        for (int py = y; py < y + h; py++)
        for (int px = x; px < x + w; px++)
        {
            int offset = (py * width + px) * 4;
            pixels[offset] = color.Red; pixels[offset + 1] = color.Green; pixels[offset + 2] = color.Blue;
            pixels[offset + 3] = 255;
        }
    }

    private static void Text(byte[] pixels, int width, int height, string text, int x, int y) =>
        DiagnosticPanel.WriteText(pixels, width, height, text, x, y, 229, 239, 226);
}

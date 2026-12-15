using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Suntukan
{
    // Presentation-only translation. Stable fighter IDs, controls, and audio filenames stay intact.
    public static class FilipinoText
    {
        static readonly Dictionary<string,string> Exact = new Dictionary<string,string>(System.StringComparer.OrdinalIgnoreCase)
        {
            ["PLAY"]="MAGLARO", ["ROSTER"]="MANLALABAN", ["CONTROLS"]="PINDUTAN",
            ["OPTIONS"]="PAGPIPILIAN", ["EXIT"]="LUMABAS", ["PRESS START"]="PINDUTIN PARA MAGSIMULA",
            ["by Ezekel Limjoco"]="Gawa ni Ezekel Limjoco", ["SUNTUKAN  /  ARCADE FIGHTING"]="SUNTUKAN / LARONG LABANAN",
            ["ENTER / CONTROLLER START / A"]="PANGUMPIRMA SA TIPAHAN O KONTROLER",
            ["SELECT GAME MODE"]="PUMILI NG URI NG LARO", ["Choose your fight."]="Pumili ng laban.",
            ["1 VS 1 / CLASSIC"]="ISA LABAN SA ISA", ["2 VS 2 / TAG TEAM"]="DALAWA LABAN SA DALAWA",
            ["CLASSIC FIGHT"]="LABANAN NG DALAWA", ["TAG BATTLE"]="LABANAN NG MAGKAKAMPI",
            ["One fighter per side. Win the rounds to take the match."]="Tig-isang manlalaban. Manalo sa mga yugto upang magwagi.",
            ["Two fighters per side. Switch partners and call assists."]="Tig-dalawang manlalaban. Magpalit at humingi ng tulong sa kakampi.",
            ["SELECT OPPONENT"]="PUMILI NG KALABAN", ["One player controls each two-fighter team."]="Isang manlalaro ang may hawak sa bawat pangkat.",
            ["One-on-one fighting."]="Harapang laban ng dalawa.", ["VS COMPUTER"]="LABAN SA KOMPYUTER",
            ["LOCAL VERSUS"]="LABAN NG DALAWANG MANLALARO", ["CPU CHALLENGE"]="HAMON NG KOMPYUTER",
            ["PLAYER VERSUS PLAYER"]="MANLALARO LABAN SA MANLALARO",
            ["Choose the computer difficulty in Match Settings."]="Piliin ang hirap ng kompyuter sa mga tuntunin ng laban.",
            ["Share a keyboard or assign separate controllers."]="Gumamit ng magkaibang pindutan o magkahiwalay na kontroler.",
            ["PLAYER SETUP"]="AYOS NG MANLALARO", ["Select each input device and lock in both sides."]="Piliin ang pindutan ng bawat manlalaro at kumpirmahin.",
            ["COMPUTER"]="KOMPYUTER", ["KEYBOARD"]="TIPAHAN", ["CONTROLLER"]="KONTROLER",
            ["READY"]="HANDA", ["PRESS CONFIRM"]="PINDUTIN PARA KUMPIRMAHIN", ["CHARACTER SELECT"]="PUMILI NG MANLALABAN",
            ["SELECT FIGHTER"]="PUMILI NG MANLALABAN", ["SELECT PARTNER"]="PUMILI NG KAKAMPI",
            ["SELECT LEAD"]="PUMILI NG UNANG LALABAN", ["LEAD / SELECT"]="UNANG LALABAN / PUMILI",
            ["PARTNER / SELECT"]="KAKAMPI / PUMILI", ["BUILD YOUR TEAM"]="BUUIN ANG PANGKAT",
            ["CHOOSE YOUR FIGHTER"]="PUMILI NG MANLALABAN", ["FIGHTING STYLE"]="PARAAN NG PAKIKIPAGLABAN",
            ["ORIGIN"]="PINAGMULAN", ["SIGNATURE"]="TANGING GALAW", ["MOVE LIST"]="MGA GALAW",
            ["PROFILE"]="PAGKAKAKILANLAN", ["PICTURE"]="LARAWAN", ["IDLE SPRITE"]="GUMAGALAW NA LARAWAN",
            ["LIGHT STRIKE"]="MAGAANG SUNTOK", ["HEAVY STRIKE"]="MABIGAT NA SUNTOK",
            ["KICK"]="SIPA", ["THROW"]="HAGIS", ["SPECIAL / 50 METER"]="NATATANGING GALAW / 50 LAKAS",
            ["ULTIMATE / 100 METER"]="PINAKAMALAKAS NA GALAW / 100 LAKAS",
            ["MATCH SETTINGS"]="MGA TUNTUNIN NG LABAN", ["Set the rules, then select your stage."]="Itakda ang tuntunin, saka pumili ng lugar.",
            ["ROUNDS"]="MGA YUGTO", ["TIMER"]="ORASAN", ["OPPONENT"]="KALABAN", ["DIFFICULTY"]="HIRAP",
            ["ENVIRONMENTAL K.O."]="PAGKATALO SA PALIGID", ["TEAM RULE"]="TUNTUNIN NG PANGKAT",
            ["P1 STARTER"]="UNANG LALABAN NG P1", ["P2 STARTER"]="UNANG LALABAN NG P2",
            ["UNLIMITED"]="WALANG HANGGANAN", ["EASY"]="MADALI", ["NORMAL"]="KATAMTAMAN", ["HARD"]="MAHIRAP",
            ["LAST TEAM STANDING"]="HULING PANGKAT NA NATITIRA", ["FIRST K.O."]="UNANG MAPABAGSAK",
            ["STAGE SELECT"]="PUMILI NG LUGAR", ["RANDOM STAGE"]="SAPALARANG LUGAR", ["RANDOM"]="SAPALARAN",
            ["ARENA"]="LUGAR NG LABAN", ["OPEN EDGES / RING OUT"]="BUKAS NA GILID / PAGKAHULOG",
            ["CLOSED BOUNDARIES"]="SARADONG GILID", ["SELECTING STAGE"]="PUMIPILI NG LUGAR",
            ["GET READY FOR THE NEXT BATTLE"]="MAGHANDA SA SUSUNOD NA LABAN", ["GET READY"]="MAGHANDA",
            ["PAUSED"]="NAKAHINTO", ["RESUME"]="IPAGPATULOY", ["SETTINGS"]="MGA TUNTUNIN",
            ["MAIN MENU"]="PANGUNAHING PILIAN", ["EXIT GAME?"]="LUMABAS SA LARO?", ["KEEP FIGHTING"]="MAGPATULOY SA LABAN",
            ["INPUT CONFIGURATION"]="AYOS NG MGA PINDUTAN", ["RESET DEFAULTS"]="IBALIK SA DATIHAN",
            ["SAVE CHANGES"]="ITAGO ANG PAGBABAGO", ["BACK"]="BUMALIK", ["BACK TO MAIN MENU"]="BUMALIK SA PANGUNAHING PILIAN",
            ["DISPLAY & SOUND"]="LARAWAN AT TUNOG", ["ON"]="BUKAS", ["OFF"]="SARADO",
            ["SUPER"]="LAKAS", ["SUPER / MAX"]="SAGAD NA LAKAS", ["SPECIAL READY"]="HANDA ANG NATATANGING GALAW",
            ["OUT"]="NATALO", ["TAG READY"]="HANDA ANG KAKAMPI", ["FINAL ROUND"]="HULING YUGTO",
            ["FIGHT!"]="LABAN!", ["K.O."]="NAPABAGSAK", ["RING OUT"]="NAHULOG SA LABAS",
            ["TIME UP"]="UBOS ANG ORAS", ["DRAW"]="TABLA", ["INF"]="WALANG HANGGANAN",
            ["YOU WIN"]="PANALO KA", ["YOU LOSE"]="NATALO KA", ["REMATCH"]="LABAN ULIT",
            ["CHANGE STAGE"]="PALITAN ANG LUGAR", ["THE NEXT CHALLENGE IS YOURS"]="SA IYO ANG SUSUNOD NA HAMON",
            ["SUNTUKAN / ARCADE"]="SUNTUKAN / PALARUAN", ["SUNTUKAN / ROSTER"]="SUNTUKAN / MGA MANLALABAN",
            ["SUNTUKAN / OPTIONS"]="SUNTUKAN / MGA PAGPIPILIAN", ["FINAL SCORE"]="HULING PUNTOS",
            ["VS"]="LABAN", ["NO METER"]="WALANG LAKAS", ["LOW"]="MABABA", ["MID"]="KATAMTAMAN", ["HIGH"]="MATAAS",
            ["BACKSTREET BRAWL"]="LABAN SA ESKINITA", ["DEEP BLUE"]="KAILALIMAN NG DAGAT",
            ["DUSTLINE EXPRESS"]="TREN SA DISYERTO", ["GRAND SLAM STADIUM"]="MALAKING ISTADYUM",
            ["LAST TRAIN"]="HULING TREN", ["DEADWATER"]="MAPANGANIB NA DAGAT",
            ["EAGLE'S EDGE"]="GILID NG AGILA", ["INFERNO'S CROWN"]="KORONA NG APOY",
            ["ROYAL OPERA"]="MAHARLIKANG TANGHALAN", ["MIDNIGHT CARNIVAL"]="PISTAHAN SA HATINGGABI",
            ["Rain-soaked backstreet. Close-quarters fighting under the city lights."]="Basang eskinita. Malapitang laban sa ilalim ng mga ilaw ng lungsod.",
            ["Submerged observation chamber. Battle beneath the ocean."]="Silid sa ilalim ng tubig. Labanan sa kailaliman ng dagat.",
            ["Desert rail yard. A dust-lit fight beside the freight train."]="Riles sa disyerto. Labanan sa tabi ng tren na nagdadala ng kargamento.",
            ["Floodlit arena. Solid walls bounce fighters back."]="Maliwanag na istadyum. Tinutulak pabalik ng matitibay na pader ang manlalaban.",
            ["Abandoned train station. Fight on the upper stone platform."]="Iniwang himpilan ng tren. Labanan sa mataas na platapormang bato.",
            ["Storm-battered cargo deck. Railings define a closed fighting arena."]="Sasakyang pandagat sa gitna ng bagyo. May harang sa magkabilang gilid.",
            ["Mountain platform above the clouds. Both edges are deadly."]="Patag na bato sa ibabaw ng ulap. Mapanganib ang magkabilang gilid.",
            ["Lava bridge. A fall from either side ends the round."]="Tulay sa ibabaw ng kumukulong bato. Ang pagkahulog ay nagtatapos sa yugto.",
            ["Gilded theater. A dramatic duel above the grand ballroom."]="Ginintuang tanghalan. Labanan sa ibabaw ng malaking bulwagan.",
            ["Neon carnival. A midnight showdown on the midway."]="Maliwanag na pistahan. Labanan sa gitna nito sa hatinggabi."
        };
        static readonly (string from,string to)[] Terms = {
            ("ARROWS", "MGA PALASO"), ("D-PAD", "PALASO"), ("LEFT", "KALIWA"), ("RIGHT", "KANAN"),
            ("ENTER", "PANGUMPIRMA"), ("ESC", "PAMBALIK"), ("SHIFT", "PANG-ANGAT"),
            ("CROSS", "KRUS"), ("CIRCLE", "BILOG"), ("START", "SIMULA"),
            ("KEYBOARD", "TIPAHAN"), ("CONTROLLER", "KONTROLER"), ("COMPUTER", "KOMPYUTER"),
            ("UP", "TAAS"), ("DOWN", "BABA"), ("SELECT", "PUMILI"), ("CONFIRM", "KUMPIRMAHIN"),
            ("BACK", "BUMALIK"), ("MOVE", "GUMALAW"), ("PLAYER", "MANLALARO"), ("FIGHTER", "MANLALABAN"),
            ("ROUND", "YUGTO"), ("ROUNDS", "MGA YUGTO"), ("HITS", "TAMA"), ("SECONDS", "SEGUNDO"),
            ("BEST OF", "PINAKAMARAMING PANALO SA"), ("STAGE", "LUGAR"), ("SOUND EFFECTS", "MGA TUNOG"),
            ("VOICE SUBTITLES", "TEKSTO NG TINIG"), ("SKIP DIALOGUE", "LAMPASAN ANG USAPAN"),
            ("FULLSCREEN", "BUONG TABING"), ("WINDOW SIZE", "LAKI NG BINTANA"), ("MASTER", "PANGKALAHATAN"),
            ("MUSIC", "MUSIKA"), ("VOICE", "TINIG"), ("ASSIST", "TULONG"), ("TAG", "KAKAMPI"),
            ("READY", "HANDA"), ("SPECIAL", "NATATANGI"), ("ULTIMATE", "PINAKAMALAKAS"),
            ("ATTACK", "ATAKE"), ("BLOCK", "SALAG"), ("GRAB", "HAWAK"), ("JUMP", "TALON"),
            ("LIGHT", "MAGAAN"), ("HEAVY", "MABIGAT"), ("KICK", "SIPA"), ("CROUCH", "YUMUKO"),
            ("WALK", "LAKAD"), ("DASH", "ARANGKADA"), ("TAUNT", "ASAR"), ("PAUSE", "HINTO"),
            ("SAVE", "ITAGO"), ("RESET", "IBALIK"), ("EXIT", "LUMABAS"), ("CONTROLS", "MGA PINDUTAN"),
            ("GAME MODE", "URI NG LARO"), ("DEVICE", "KAGAMITAN"), ("INPUT", "PINDUTAN"),
            ("METER", "LAKAS"), ("NO", "WALANG"), ("VICTORY", "PANALO"), ("WINS", "NANALO"),
            ("SCORE", "PUNTOS"), ("TEAM", "PANGKAT"), ("FINAL", "HULING"), ("CHANGE", "PALITAN"), ("INTRO", "PANIMULA"), ("SKIP", "LAMPASAN"),
            ("REPLAY", "ULITIN"), ("PICTURE", "LARAWAN"), ("SPRITE", "GUMAGALAW NA LARAWAN"),
            ("DISCONNECTED", "NAWALAN NG KONEKSIYON"), ("CANCELS", "KINAKANSELA"),
            ("CONFLICT", "MAGKASALUNGAT"), ("SHARED KEY", "MAGKAPAREHONG PINDUTAN"),
            ("DEFAULTS", "DATIHAN"), ("CHANGES", "MGA PAGBABAGO")
        };
        static readonly Dictionary<string,string> Cache = new Dictionary<string,string>();
        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            if (Cache.TryGetValue(text, out var cached)) return cached;
            if (Exact.TryGetValue(text, out var result)) return result;
            result = text;
            foreach (var term in Terms)
                result = Regex.Replace(result, @"\b" + Regex.Escape(term.from) + @"\b", term.to, RegexOptions.IgnoreCase);
            Cache[text] = result;
            return result;
        }
    }
}

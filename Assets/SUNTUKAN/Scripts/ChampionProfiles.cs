namespace Suntukan
{
    public sealed class ChampionProfile
    {
        public string title,origin,style,bio,strength,tactic,signature;
        public ChampionProfile(string title,string origin,string style,string bio,string strength,string tactic,string signature)
        {this.title=title;this.origin=origin;this.style=style;this.bio=bio;this.strength=strength;this.tactic=tactic;this.signature=signature;}
    }
    public static class ChampionProfiles
    {
        static readonly ChampionProfile[] Profiles={
            new ChampionProfile("ANG MANDIRIGMANG MAY TANIKALA","ESKINITA SA LUNGSOD","HAWAKAN AT MALAPITANG LABAN",
                "Teritoryo ni Draven ang malapitang laban. Ginagamit niya ang tanikala upang hilahin at ibagsak ang kalaban. Mahusay siyang pumili kung saan magaganap ang susunod na sagupaan.",
                "HAWAKAN AT DIIN","Lumapit, piliting sumalag ang kalaban, at saka gamitin ang tanikala.","Hinihila ng Iron Snare ang kalaban bago ito ibagsak nang malakas."),
            new ChampionProfile("ANG MAILAP NA MAMAMATAY-TAO","DI-ALAM","NINJUTSU AT PALIHIM NA ATAKE",
                "Isang mapanlinlang na hakbang at mabilis na talim ang sandata ni Shinra. Hinahanap niya ang puwang sa depensa ng kalaban. Higit niyang pinahahalagahan ang tiyak na tama kaysa padalos-dalos na palitan.",
                "BILIS AT GANTING ATAKE","Palampasin ang suntok, lumapit, at umatras bago makaganti ang kalaban.","Ginagawang matalim na hampas ng Shadow Step ang mabilis na paglapit."),
            new ChampionProfile("ANG MARANGAL NA KABALYERO","SAMAHANG MAHARLIKA","ESPADA AT BALUTING PANLABAN",
                "Dala ni Aegis ang tungkulin sa bawat tunggalian. Dahil sa kanyang baluti at malaking espada, maingat siyang nagpapanatili ng agwat bago bumawi nang buong lakas.",
                "ABOT AT MALAKAS NA GANTI","Panatilihin ang agwat sa harap ng espada. Umatake kapag may malinaw na puwang.","Ibinabagsak ng Divine Strike ang espada sa isang malakas na ginintuang hampas."),
            new ChampionProfile("ANG MANDIRIGMA NG HANGIN","NAGLALAKBAY NA PAARALAN","SINING NG PAKIKIPAGLABAN SA HANGIN",
                "Para kay Jade, sapat na ang maliit na puwang upang makalusot sa depensa. Mabilis na mga hakbang at sunod-sunod na hampas ang kanyang sandata.",
                "LIKSI AT SUNOD-SUNOD NA ATAKE","Maunang gumalaw. Pagsamahin ang magaang mga suntok at Gale Rush.","Nagdadala ang Gale Rush ng mabilis na sunod-sunod na hampas sa gitna ng hangin."),
            new ChampionProfile("ANG HALIMAW NG KADILIMAN","KAILALIMAN","KUKO AT MALAPITANG LABAN",
                "Ramdam ang bigat ni Gorath bago pa man siya umatake. Mahahaba niyang kuko at madidilim na bugso ng lakas ang dala niya sa bawat sagupaan.",
                "LAKAS AT MALAWAK NA ATAKE","Dahan-dahang lumapit. Gawing mahal ang bawat malapitang palitan.","Nagpapakawala ang Abyssal Roar ng malakas na bugso ng lilang enerhiya."),
            new ChampionProfile("ANG MALAKAS NA MAMBUBUNO","MGA TRIBO SA BUNDOK","BUNO AT HAGIS",
                "Malakas ang hawak ni Titan. Lumalaban siya sa pamamagitan ng paghagis at mga pagbagsak na yumanig sa lupa. Matiyaga siyang lumapit bago gamitin ang buong lakas.",
                "HAGIS AT MABIGAT NA TAMA","Lumapit sa depensa. Ihagis ang kalaban kapag tumigil ito sa paggalaw.","Ginagawang malakas na pagbagsak ng Mountain Breaker ang mahigpit na hawak."),
            new ChampionProfile("ANG MAHIKERO NG YELO","HILAGANG KABUNDUKAN","SALAMANGKA NG YELO",
                "Maingat na naghahanda si Frost bago lumaban. Pinipigil ng yelo ang paglapit ng kalaban at binibigyan siya ng puwang para sa susunod na salamangka.",
                "AGWAT AT PAGKONTROL SA LUGAR","Panatilihin ang agwat. Gumamit ng salamangka habang lumalapit ang kalaban.","Nagpapadala ang Glacial Storm ng nagyeyelong atake sa harap ni Frost."),
            new ChampionProfile("ANG MATANDANG GURO","SILANGANG MONASTERYO","NAKAGAWIANG SINING NG PAKIKIPAGLABAN",
                "Mahusay si Senji sa pagtantiya ng agwat at oras. Maiikling hampas ng palad at maingat na hakbang ang bumubuo sa kanyang paraan. Mahalaga sa kanya ang isang tiyak na puwang.",
                "TIYEMPO AT TIYAK NA GANTI","Manatili sa labas ng abot ng suntok. Gumanti kapag may puwang.","Naghahatid ang Empty Palm ng tiyak na hampas na matagal magpatigil sa kalaban.")
        };
        public static ChampionProfile Get(string name)
        {
            string[] names={"DRAVEN","SHINRA","AEGIS","JADE","GORATH","TITAN","FROST","SENJI"};
            int index=System.Array.IndexOf(names,name.ToUpperInvariant());return Profiles[index<0?0:index];
        }
    }
}

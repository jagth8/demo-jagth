using System.Collections.Generic;

namespace Gra
{
    // Tabela tłumaczeń dema: polski tekst → { angielski, japoński }. Szablony z {0}, {1} zachowują znaczniki.
    public static class GameTextTable
    {
        public static readonly Dictionary<string, string[]> Entries = Build();

        private static Dictionary<string, string[]> Build()
        {
            var t = new Dictionary<string, string[]>();
            Add(t, "Plecak",
                "Backpack",
                "バックパック");
            Add(t, "Ta kieszeń jest pusta. Wybierz przedmiot w innej kieszeni i przenieś go tutaj.",
                "This pocket is empty. Pick an item in another pocket and move it here.",
                "このポケットは空です。別のポケットでアイテムを選び、ここへ移動してください。");
            Add(t, "Kliknij przedmiot, a potem wybierz kieszeń, do której ma trafić.",
                "Click an item, then choose the pocket it should go to.",
                "アイテムをクリックし、移動先のポケットを選んでください。");
            Add(t, "Przenieś wybrany przedmiot do:",
                "Move the selected item to:",
                "選んだアイテムの移動先:");
            Add(t, "I albo Esc: zamknij",
                "I or Esc: close",
                "I または Esc: 閉じる");
            Add(t, "{0} (statua)",
                "{0} (statue)",
                "{0}(像)");
            Add(t, "Wybierz dwóch różnych rodziców.",
                "Choose two different parents.",
                "異なる親を2体選んでください。");
            Add(t, "Wszystkie miejsca na jajka są zajęte.",
                "All egg slots are taken.",
                "卵のスロットがすべて埋まっています。");
            Add(t, "Jajko złożone. Wykluje się za {0} s.",
                "Egg laid. It will hatch in {0} s.",
                "卵を産みました。{0} 秒で孵化します。");
            Add(t, "Drużyna jest pełna. Jajko poczeka na wolne miejsce.",
                "The party is full. The egg will wait for a free slot.",
                "パーティがいっぱいです。卵は空きができるまで待ちます。");
            Add(t, "Wykluł się: {0}!",
                "Hatched: {0}!",
                "孵化しました: {0}!");
            Add(t, "H: hodowla (jajko gotowe do odbioru!)",
                "H: breeding (an egg is ready to collect!)",
                "H: 育て屋(卵を受け取れます!)");
            Add(t, "H: hodowla",
                "H: breeding",
                "H: 育て屋");
            Add(t, "Hodowla",
                "Breeding",
                "育て屋");
            Add(t, "Rodzice (kliknij dwóch potworów z drużyny):",
                "Parents (click two monsters from the party):",
                "親(パーティからモンスターを2体クリック):");
            Add(t, "Drużyna jest pusta. Najpierw złap potwora.",
                "The party is empty. Catch a monster first.",
                "パーティが空です。まずモンスターを捕まえましょう。");
            Add(t, "Złóż jajko",
                "Lay an egg",
                "卵を産ませる");
            Add(t, "Jajka:",
                "Eggs:",
                "卵:");
            Add(t, "{0}. puste",
                "{0}. empty",
                "{0}. 空き");
            Add(t, "{0}. wykluło się: {1}",
                "{0}. hatched: {1}",
                "{0}. 孵化しました: {1}");
            Add(t, "Odbierz",
                "Collect",
                "受け取る");
            Add(t, "{0}. jajko, za {1} s",
                "{0}. egg, {1} s left",
                "{0}. 卵、あと {1} 秒");
            Add(t, "H albo Esc: zamknij",
                "H or Esc: close",
                "H または Esc: 閉じる");
            Add(t, "Za mało materiału na sadzonkę: potrzeba {0} x {1}.",
                "Not enough material to plant: need {0} x {1}.",
                "植えるための素材が足りません。必要: {0} x {1}。");
            Add(t, "Zasadzono. Poczekaj, aż dojrzeje.",
                "Planted. Wait for it to ripen.",
                "植えました。育つまで待ちましょう。");
            Add(t, "R: zasadź ({0} x {1})",
                "R: plant ({0} x {1})",
                "R: 植える({0} x {1})");
            Add(t, "Rośnie… {0} s",
                "Growing… {0} s",
                "成長中… {0} 秒");
            Add(t, "Dojrzałe! Rozbij to wypuszczonym potworem (Enter).",
                "Ripe! Smash it with a summoned monster (Enter).",
                "育ちました!呼び出したモンスターで壊しましょう(Enter)。");
            Add(t, "Drużyna ({0}/{1})",
                "Party ({0}/{1})",
                "パーティ({0}/{1})");
            Add(t, "{0} x{1}, szansa {2}% (V: zmień kulę)",
                "{0} x{1}, chance {2}% (V: change ball)",
                "{0} x{1}、確率 {2}%(V: ボール変更)");
            Add(t, "[F]: rzuć kulę w {0}",
                "[F]: throw a ball at {0}",
                "[F]: {0} にボールを投げる");
            Add(t, "Ekwipunek wyczyszczony.",
                "Inventory cleared.",
                "インベントリを空にしました。");
            Add(t, "{0} x{1} (do statuy)",
                "{0} x{1} (for the statue)",
                "{0} x{1}(像用)");
            Add(t, "Tym razem nic nie wypadło.",
                "Nothing dropped this time.",
                "今回は何も落ちませんでした。");
            Add(t, "Zdobyto: {0}",
                "Obtained: {0}",
                "入手: {0}");
            Add(t, "Na start: {0} x{1}",
                "Starting item: {0} x{1}",
                "初期アイテム: {0} x{1}");
            Add(t, "Ognik wyzerowany.",
                "Ognik reset.",
                "オグニクをリセットしました。");
            Add(t, "Naciśnij [E]: Porozmawiaj z Ognikiem",
                "Press [E]: Talk to Ognik",
                "[E] を押す: オグニクと話す");
            Add(t, "Ognik — poziom {0}",
                "Ognik — level {0}",
                "オグニク — レベル {0}");
            Add(t, " (maks.)",
                " (max)",
                "(最大)");
            Add(t, "Punkty: {0}",
                "Points: {0}",
                "ポイント: {0}");
            Add(t, "Punkty: {0}   Do następnego poziomu: {1}",
                "Points: {0}   To next level: {1}",
                "ポイント: {0}   次のレベルまで: {1}");
            Add(t, "Szansa na bonusowy fragment z potwora: {0}% (10% + 3% za każdy poziom).",
                "Chance of a bonus fragment from a monster: {0}% (10% + 3% per level).",
                "モンスターからボーナス欠片が出る確率: {0}%(10% + レベルごとに 3%)。");
            Add(t, "W plecaku masz {0} fragmentów, warte {1} punktów (ranga r = r punktów).",
                "You carry {0} fragments worth {1} points (rank r = r points).",
                "バックパックに欠片が {0} 個あり、{1} ポイント分です(ランク r = r ポイント)。");
            Add(t, "W plecaku nie masz fragmentów potworów.",
                "You have no monster fragments in your backpack.",
                "バックパックにモンスターの欠片がありません。");
            Add(t, "Oddaj wszystkie fragmenty",
                "Give all fragments",
                "欠片をすべて渡す");
            Add(t, "E albo Esc: zamknij",
                "E or Esc: close",
                "E または Esc: 閉じる");
            Add(t, "Oddano {0} fragmentów: +{1} punktów.",
                "Gave {0} fragments: +{1} points.",
                "欠片を {0} 個渡しました: +{1} ポイント。");
            Add(t, "Ognik awansował na poziom {0}!",
                "Ognik reached level {0}!",
                "オグニクがレベル {0} になりました!");
            Add(t, "Język: {0}",
                "Language: {0}",
                "言語: {0}");
            Add(t, "Drużyna wyczyszczona.",
                "Party cleared.",
                "パーティを空にしました。");
            Add(t, "Potwór stracił przytomność. Wróci za chwilę.",
                "The monster was knocked out. It will be back soon.",
                "モンスターは気絶しました。まもなく戻ります。");
            Add(t, "Nie masz potwora na tym miejscu drużyny.",
                "You have no monster in this party slot.",
                "このパーティ枠にモンスターはいません。");
            Add(t, "Potwór jeszcze odpoczywa.",
                "The monster is still resting.",
                "モンスターはまだ休んでいます。");
            Add(t, "Wypuszczono: {0}. Klawisz {1} go chowa.",
                "Summoned: {0}. Press {1} to recall it.",
                "呼び出しました: {0}。{1} キーで戻せます。");
            Add(t, "Wybrana kula: {0} (masz {1}).",
                "Selected ball: {0} (you have {1}).",
                "選択中のボール: {0}(所持 {1})。");
            Add(t, "Drużyna jest pełna (F9 ją czyści).",
                "The party is full (F9 clears it).",
                "パーティがいっぱいです(F9 で空にできます)。");
            Add(t, "Nie masz kuli: {0}. V zmienia kulę, sklep (T) je sprzedaje.",
                "You have no {0}. V changes the ball, the shop (T) sells them.",
                "{0} がありません。V でボールを変更、ショップ(T)で購入できます。");
            Add(t, "Złapano: {0}! ({1})",
                "Caught: {0}! ({1})",
                "捕獲しました: {0}!({1})");
            Add(t, "{0} wyrwał się z kuli (szansa była {1}%).",
                "{0} broke free of the ball (the chance was {1}%).",
                "{0} はボールから逃げ出しました(確率は {1}% でした)。");
            Add(t, "Kupiono: {0}.",
                "Bought: {0}.",
                "購入しました: {0}。");
            Add(t, "Za niski poziom Ognika (potrzeba {0}).",
                "Ognik level too low (need {0}).",
                "オグニクのレベルが足りません(必要: {0})。");
            Add(t, "Brakuje materiałów.",
                "Not enough materials.",
                "素材が足りません。");
            Add(t, "T: sklep",
                "T: shop",
                "T: ショップ");
            Add(t, "Sklep",
                "Shop",
                "ショップ");
            Add(t, "Poziom Ognika: {0} (wyższy odblokowuje lepsze towary)",
                "Ognik level: {0} (a higher level unlocks better goods)",
                "オグニクのレベル: {0}(上がるとより良い品が解放されます)");
            Add(t, "(poziom Ognika {0})",
                "(Ognik level {0})",
                "(オグニクのレベル {0})");
            Add(t, "Koszt: {0}",
                "Cost: {0}",
                "コスト: {0}");
            Add(t, "Kup",
                "Buy",
                "買う");
            Add(t, "T albo Esc: zamknij. Kupione rzeczy znajdziesz w plecaku (I).",
                "T or Esc: close. You will find what you bought in the backpack (I).",
                "T または Esc: 閉じる。購入した物はバックパック(I)にあります。");
            Add(t, "Strzałki: ruch   Q/E: obrót kamery   Kółko: zoom   Enter: atak   Spacja: przewrotka   F: rzuć kulę   V: zmień kulę   1–6: wypuść potwora (Z: skok)   I: plecak   E: Ognik   F8: język   F9/F10: wyczyść drużynę/materiały",
                "Arrows: move   Q/E: rotate camera   Wheel: zoom   Enter: attack   Space: roll   F: throw ball   V: change ball   1–6: summon monster (Z: jump)   I: backpack   E: Ognik   F8: language   F9/F10: clear party/materials",
                "矢印: 移動   Q/E: カメラ回転   ホイール: ズーム   Enter: 攻撃   Space: ローリング   F: ボールを投げる   V: ボール変更   1–6: モンスター呼び出し(Z: ジャンプ)   I: バックパック   E: オグニク   F8: 言語   F9/F10: パーティ/素材を空にする");
            Add(t, "Drewno",
                "Wood",
                "木材");
            Add(t, "Kamień",
                "Stone",
                "石");
            Add(t, "Mikstura",
                "Potion",
                "ポーション");
            Add(t, "Wielka mikstura",
                "Big potion",
                "大きなポーション");
            Add(t, "Kula chwytająca",
                "Catching ball",
                "捕獲ボール");
            Add(t, "Silna kula chwytająca",
                "Strong catching ball",
                "強い捕獲ボール");
            Add(t, "Kula mistrzowska",
                "Master ball",
                "マスターボール");
            Add(t, "Odłamek",
                "Shard",
                "かけら");
            Add(t, "Fragment potwora (ranga {0})",
                "Monster fragment (rank {0})",
                "モンスターの欠片(ランク {0})");
            Add(t, "Common items",
                "Common items",
                "一般アイテム");
            Add(t, "Healing items",
                "Healing items",
                "回復アイテム");
            Add(t, "Catching items",
                "Catching items",
                "捕獲アイテム");
            Add(t, "Key items",
                "Key items",
                "大切なもの");
            Add(t, "Farming items",
                "Farming items",
                "農業アイテム");
            Add(t, "Crafting materials",
                "Crafting materials",
                "クラフト素材");
            return t;
        }

        private static void Add(Dictionary<string, string[]> table, string polish, string english, string japanese)
        {
            table[polish] = new[] { english, japanese };
        }
    }
}

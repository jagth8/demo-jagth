using StatuaNagrod.Gameplay;
using UnityEngine;

namespace Gra
{
    // Most między grą a dodatkiem „Statua Nagród”:
    //  - poziom Ognika z gry jest przekazywany statui (PlayerStateHolder.SetOgnikLevel), więc statua z „Zwiększoną szansą” go używa,
    //  - gdy okno statuy jest otwarte, gra jest zatrzymana (żeby postać nie chodziła i nikt nie bił gracza w tle).
    public class StatueBridge : MonoBehaviour
    {
        private bool pausedByStatue;

        private void Update()
        {
            SyncOgnikLevel();
            SyncPause();
        }

        private void OnDisable()
        {
            if (pausedByStatue)
            {
                Time.timeScale = 1f;
                pausedByStatue = false;
            }
        }

        private static void SyncOgnikLevel()
        {
            PlayerStateHolder holder = PlayerStateHolder.Current;
            OgnikHolder ognik = OgnikHolder.Current;
            if (holder == null || ognik == null || ognik.Progress == null)
                return;

            int level = ognik.Progress.Level;
            if (holder.OgnikLevel != level)
                holder.SetOgnikLevel(level);
        }

        private void SyncPause()
        {
            bool open = StatueWindow.AnyOpen;
            if (open && !pausedByStatue && Time.timeScale != 0f)
            {
                Time.timeScale = 0f;
                pausedByStatue = true;
            }
            else if (!open && pausedByStatue)
            {
                Time.timeScale = 1f;
                pausedByStatue = false;
            }
        }
    }
}

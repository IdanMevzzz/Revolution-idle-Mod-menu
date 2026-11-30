using MelonLoader;
using UnityEngine;
using Il2Cpp;
using System.Collections;
using System.IO;

[assembly: MelonInfo(typeof(RevolutionIdleMod.ModMenu), "RevolutionIdleMod", "1.0.0", "WzoUK")]
[assembly: MelonGame("", "Revolution Idle")]

namespace RevolutionIdleMod
{
    public class ModMenu : MelonMod
    {
        private bool _showMenu = false;
        private bool _soulsRunning = false;
        private string _flagFile = Path.Combine(
            System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile),
            "RevolutionIdleMod", "done.txt"
        );

        public override void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.F1))
                _showMenu = !_showMenu;
        }

        public override void OnGUI()
        {
            if (!_showMenu) return;
            GUI.Box(new Rect(10, 10, 220, 370), "Revolution Idle Mod Menu\n[F1 to close]");
            if (_soulsRunning)
                GUI.Label(new Rect(20, 40, 200, 20), "Adding souls, please wait...");
            if (GUI.Button(new Rect(20, 60, 200, 30), "Add 500M Souls"))
                if (!_soulsRunning && !File.Exists(_flagFile))
                    MelonCoroutines.Start(AddSoulsLoop());
            if (GUI.Button(new Rect(20, 100, 200, 30), "Reset Souls Flag"))
                if (File.Exists(_flagFile)) { File.Delete(_flagFile); MelonLogger.Msg("Souls flag reset!"); }
            if (GUI.Button(new Rect(20, 140, 200, 30), "Reach Infinity"))
                try { var dd = GetDD(); if (dd != null) dd.ReachInfinity(); } catch {}
            if (GUI.Button(new Rect(20, 180, 200, 30), "Reach Eternity"))
                try { var dd = GetDD(); if (dd != null) dd.ReachEternity(); } catch {}
            if (GUI.Button(new Rect(20, 220, 200, 30), "Reach Unity"))
                try { var dd = GetDD(); if (dd != null) dd.ReachUnity(); } catch {}
            if (GUI.Button(new Rect(20, 260, 200, 30), "Unlock All Achievements"))
                try { var dd = GetDD(); if (dd != null) dd.UnlockAllAch(); } catch {}
            if (GUI.Button(new Rect(20, 300, 200, 30), "Buy All Animals"))
                try { var dd = GetDD(); if (dd != null) dd.BuyAllAnimals(); } catch {}
            if (GUI.Button(new Rect(20, 340, 200, 30), "Speed x10"))
                try { var dd = GetDD(); if (dd != null) dd.ChangeGameSpeed(10f); } catch {}
            if (GUI.Button(new Rect(20, 140, 200, 30), "AddTimeFlux"))
                try { var dd = GetDD(); if (dd != null) dd.AddTimeFlux(99999999999); } catch {}
        }

        private DisplayDebug GetDD()
        {
            var all = Resources.FindObjectsOfTypeAll<DisplayDebug>();
            return all.Count > 0 ? all[0] : null;
        }

        private IEnumerator AddSoulsLoop()
        {
            _soulsRunning = true;
            var dd = GetDD();
            if (dd != null)
            {
                for (int i = 0; i < 500; i++) { dd.AddSouls(); yield return null; }
                Directory.CreateDirectory(Path.GetDirectoryName(_flagFile)!);
                File.WriteAllText(_flagFile, "done");
                MelonLogger.Msg("500M souls added!");
            }
            _soulsRunning = false;
        }
    }
}

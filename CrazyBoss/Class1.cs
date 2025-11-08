using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HutongGames.PlayMaker.Actions;
using Modding;
using Vasi;

namespace CrazyBoss
{
    public class HiveKnight:Mod
    {
        public override string GetVersion() => "1.0.0";
        public override void Initialize()
        {
            On.PlayMakerFSM.Start += PlayMakerFSM_Start;
        }

        private void PlayMakerFSM_Start(On.PlayMakerFSM.orig_Start orig, PlayMakerFSM self)
        {
            if (  self.gameObject.name == "Hive Knight" && self.FsmName == "Control" )
            {
                Random random = new Random();
                int randomNumber = random.Next(0, 2); // 生成0或1
                self.GetState("Idle").AddMethod(() =>
                {
                    if(randomNumber == 0)
                        self.SetState("Bee Roar Antic");
                    else
                    {
                        self.SetState("Glob Antic 1");
                    }
                });
            }
        }
    }
}

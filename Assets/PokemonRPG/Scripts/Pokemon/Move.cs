using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PokemonGame
{
    // pokemonが実際に使うときの技データ
    public class Move
    {
        // 技のマスターデータをもつ
        // 使いやすいようにするためにPPをもつ

        // Pokemon.csが参照するのでpublicにしておく
        public MoveBase Base { get; set; }
        public int PP { get; set; }

        // 初期設定
        public Move(MoveBase pBase)
        {
            Base = pBase;
            PP = pBase.PP;
        }
    }
}

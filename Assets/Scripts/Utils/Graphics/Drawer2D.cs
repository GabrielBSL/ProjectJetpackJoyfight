using System.Collections.Generic;
using UnityEngine;

namespace Utils.Graphics
{
    public static class Drawer2D
    {
        public static bool OverlapBox(Vector2 origin, Vector2 size, LayerMask layer, Color noHitColor, Color hitColor)
        {
            //Instancia uma caixa dada as medidas fornecidas que serão usadas para verificar colisões com a layer passada pelo jogador
            var hit = Physics2D.OverlapBox(origin, size, 0, layer);
            var halfSize = size / 2;

            //Seta a cor da caixa, dependendo de se a caixa registrou alguma colisão ou não
            Color boxColor = hit ? hitColor : noHitColor;

            //Desenha a caixa no editor da Unity
            Debug.DrawRay(origin - halfSize, Vector2.up * size.y, boxColor);
            Debug.DrawRay(origin - halfSize, Vector2.right * size.x, boxColor);
            Debug.DrawRay(origin + halfSize, Vector2.left * size.x, boxColor);
            Debug.DrawRay(origin + halfSize, Vector2.down * size.y, boxColor);
            return hit;
        }
    }
}


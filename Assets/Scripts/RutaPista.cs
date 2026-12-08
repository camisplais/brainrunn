using UnityEngine;

public class RutaPista : MonoBehaviour
{
    //puntos por el centro de la pista, en el orden en que se recorre
    //los usan los carros de la compu para manejar y todos para contar vueltas
    public Vector2[] puntos;

    //dibuja la ruta en la vista Scene (linea amarilla) para poder verla y mover puntos
    private void OnDrawGizmos()
    {
        if (puntos == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        for (int i = 0; i < puntos.Length; i++)
        {
            //el ultimo punto se une con el primero
            Vector2 siguiente = puntos[(i + 1) % puntos.Length];
            Gizmos.DrawLine(puntos[i], siguiente);
            Gizmos.DrawWireSphere(puntos[i], 0.08f);
        }
    }
}

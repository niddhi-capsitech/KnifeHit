using UnityEngine;

public class KnifeRemaining : MonoBehaviour
{

    public bool isKnifeAvailable = false;

    public void GetKnife()
    {
       if(transform.childCount > 1)
        {
            isKnifeAvailable = true;
        }
        else
        {
            isKnifeAvailable = false;
        }
    }
}

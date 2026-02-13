using UnityEngine;

namespace Credits
{
    public class CreditsController : MonoBehaviour
    {
        [SerializeField] private GameObject credits;

        private void Update()
        {
            if(!Input.GetKeyDown(KeyCode.Escape))
                return;
            
            credits.SetActive(!credits.activeSelf);
        }
    }
}
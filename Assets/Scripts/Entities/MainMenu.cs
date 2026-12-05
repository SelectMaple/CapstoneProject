using UnityEngine;
using UnityEngine.SceneManagement;

namespace Veilya
{
    public class MainMenu : MonoBehaviour
    {
        public void StartGame()
        {
            SceneManager.LoadScene("V_Game");
        }
    }
}

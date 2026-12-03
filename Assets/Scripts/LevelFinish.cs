using UnityEngine;

public class LevelFinsih : MonoBehaviour
{
    [SerializeField] GameObject playerControl;
    [SerializeField] AudioSource levelJingle;
    [SerializeField] GameObject levelBGM;

    [SerializeField] GameObject fadeout;

    private void OnTriggerEnter(Collider other)
    {
        playerControl.GetComponent<PlayerControls>().enabled = false;
        playerControl.GetComponent<Animator>().Play("Idle");
        levelBGM.SetActive(false);
        levelJingle.Play();
        fadeout.SetActive(true);
    }
   
}

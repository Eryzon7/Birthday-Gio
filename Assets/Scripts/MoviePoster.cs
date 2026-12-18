using UnityEngine;

public enum MiniGame { LaLaLand, ProjectHailMary, Coco, HungerGames, PridePrejudice } // use your own names

public class MoviePoster : MonoBehaviour
{
    bool played = false;
    [SerializeField] Sprite poster;

    public MiniGame game;
    private void Awake()
    {
        if (GameData.Instance.gamePlayed[(int)game])
        {
            //grayscale imaga 
            bool played = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (played) return;
    }

}

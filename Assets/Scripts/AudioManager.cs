using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource[] bgmAudios;
    [SerializeField] private AudioSource[] sfxAudios;

    private float currentBgmVolume = 1f;
    private float currentSfxVolume = 1f;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //CheckCurrentScene();
    }

    private void Start()
    {


        // Mengambil nilai volume awal dari AudioSource pertama jika ada
        if (bgmAudios.Length > 0 && bgmAudios[0] != null)
            currentBgmVolume = bgmAudios[0].volume;

        if (sfxAudios.Length > 0 && sfxAudios[0] != null)
            currentSfxVolume = sfxAudios[0].volume;
    }

    private void Update()
    {

    }

    private void CheckCurrentScene()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (currentSceneIndex == 0)
        {
            StopBGM(BgmType.levelMain);
            StopBGM(BgmType.levelBoss);

            PlayBGM(BgmType.mainMenu, true);
        }
        else if (currentSceneIndex == 4)
        {
            StopBGM(BgmType.levelMain);

            PlayBGM(BgmType.levelBoss, true);
        }
        else
        {
            StopBGM(BgmType.mainMenu);

            PlayBGM(BgmType.levelMain, true);
        }
    }

    // Fungsi mengubah volume BGM
    public void SetBGMVolume(float volume)
    {
        currentBgmVolume = volume;
        foreach (AudioSource bgm in bgmAudios)
        {
            if (bgm != null)
                bgm.volume = volume;
        }
    }

    // Fungsi mengubah volume SFX
    public void SetSFXVolume(float volume)
    {
        currentSfxVolume = volume;
        foreach (AudioSource sfx in sfxAudios)
        {
            if (sfx != null)
                sfx.volume = volume;
        }
    }

    public float GetBGMVolume() => currentBgmVolume;
    public float GetSFXVolume() => currentSfxVolume;

    // Fungsi pemutar SFX
    public void PlaySFX(SfxType type, bool loop = false)
    {
        int index = (int)type;
        if (index >= 0 && index < sfxAudios.Length)
        {
            sfxAudios[index].loop = loop;
            sfxAudios[index].Play();
        }
        else
        {
            Debug.LogWarning("SFX index tidak ditemukan!");
        }
    }

    public void StopSFX(SfxType type)
    {
        int index = (int)type;
        if (index >= 0 && index < sfxAudios.Length)
        {
            sfxAudios[index].Stop();
        }
    }

    // Fungsi pemutar BGM
    public void PlayBGM(BgmType type, bool loop = true)
    {
        int index = (int)type;
        if (index >= 0 && index < bgmAudios.Length)
        {
            bgmAudios[index].loop = loop;
            bgmAudios[index].Play();
        }
        else
        {
            Debug.LogWarning("BGM index tidak ditemukan!");
        }
    }

    public void StopBGM(BgmType type)
    {
        int index = (int)type;
        if (index >= 0 && index < bgmAudios.Length)
        {
            bgmAudios[index].Stop();
        }
    }
}

public enum BgmType
{
    mainMenu = 0,
    levelMain = 1,
    levelBoss = 2
}

public enum SfxType
{
    blockExplode = 0,
    bossShoot = 1,
    bossMove = 2,
    tankExplode = 3,
    tankShooting = 4
}



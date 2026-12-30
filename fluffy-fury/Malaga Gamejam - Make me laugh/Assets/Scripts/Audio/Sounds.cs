using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Sounds
{
    //AudioClip randomSound = AudioManager.instance.RandomAudioFromResources(AudioManager.instance.magicSounds);

    //AudioManager.instance.PlaySound(randomSound, 1, "MagicProjectiles", Vector3.zero);

    //AudioManager.instance.PlaySoundRandomPitch(randomSound, 1, 0.7f, 1.2f, "MagicProjectiles", Vector3.zero);
    public static Object[] projectileSounds;
    public static Object[] Propsounds;
    public static Object[] stepSounds;
    public static Object[] music;
    public static Object[] other;
    public static Object[] ui;

    //Damage
    public static Object[] audioDamageHitSmall;
    public static Object[] audioDamageHitBig;

    public static Object[] audioDamageGoreGush;
    
    public static Object[] audioDamageCriticalTake;
    public static Object[] audioDamageCriticalGive;

    //Player
    public static Object[] audioPlayerHurt;
    public static Object[] audioPlayerAbility;


    public static void GetSounds()
    {
        projectileSounds = Resources.LoadAll("Audio/MagicSounds", typeof(AudioClip));
        Propsounds = Resources.LoadAll("Audio/PropSounds", typeof(AudioClip));
        stepSounds = Resources.LoadAll("Audio/StepSounds", typeof(AudioClip));
        music = Resources.LoadAll("Audio/Music", typeof(AudioClip));
        other = Resources.LoadAll("Audio/Other", typeof(AudioClip));
        ui = Resources.LoadAll("Audio/UI", typeof(AudioClip));

        //Damage
        audioDamageHitSmall = Resources.LoadAll("Audio/Damage/HitSmall", typeof(AudioClip));
        audioDamageHitBig = Resources.LoadAll("Audio/Damage/HitBig", typeof(AudioClip));

        audioDamageGoreGush = Resources.LoadAll("Audio/Damage/Gore/Gush", typeof(AudioClip));

        audioDamageCriticalTake = Resources.LoadAll("Audio/Damage/Critical/Take", typeof(AudioClip));
        audioDamageCriticalGive = Resources.LoadAll("Audio/Damage/Critical/Give", typeof(AudioClip));


        //Player
        audioPlayerHurt = Resources.LoadAll("Audio/Player/Hurt", typeof(AudioClip));
        audioPlayerAbility = Resources.LoadAll("Audio/Player/Ability", typeof(AudioClip));
    }
}

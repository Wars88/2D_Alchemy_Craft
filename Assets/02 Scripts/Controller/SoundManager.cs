using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using static Won.Constants;

namespace Won
{
    public class SoundManager : MonoBehaviour
    {
        [Header("구독할 이벤트 채널")]
        [SerializeField] private AudioEventChannelSO _playChannel;
        [SerializeField] private AudioEventChannelSO _stopChannel;
        [SerializeField] private FloatEventChannelSO _onBGMChanged;
        [SerializeField] private FloatEventChannelSO _onSFXChanged;


        [Header("설정해둔 오디오 믹서 그룹")]
        [SerializeField] private AudioMixerGroup _bgmMixerGroup;
        [SerializeField] private AudioMixerGroup _sfxMixerGroup;

        [Header("스피커 (미리 달아두거나 생성)")]
        [SerializeField] private List<AudioSource> _audioSources = new();

        private void OnEnable()
        {
            _playChannel?.Subscribe(PlayAudio, "SoundManager");
            _stopChannel?.Subscribe(StopAudio, "SoundManager");
            _onBGMChanged?.Subscribe(HandleBGMChanged, "SoundManager");
            _onSFXChanged?.Subscribe(HandleSFXChanged, "SoundManager");

        }

        private void OnDisable()
        {
            _playChannel?.Unsubscribe(PlayAudio, "SoundManager");
            _stopChannel?.Unsubscribe(StopAudio, "SoundManager");
            _onBGMChanged?.Unsubscribe(HandleBGMChanged, "SoundManager");
            _onSFXChanged?.Unsubscribe(HandleSFXChanged, "SoundManager");
        }

        private void PlayAudio(AudioCueSO audioCue)
        {
            if (audioCue == null) return;

            // BGM인지 SFX인지에 따라 목표 믹서 그룹을 결정
            AudioMixerGroup targetMixerGroup = audioCue.GroupType == AudioGroupType.BGM ? _bgmMixerGroup : _sfxMixerGroup;

            if (audioCue.GroupType == AudioGroupType.SFX && !audioCue.IsLoop)
            {
                // 단발성 효과음은 스피커 하나(0번)를 계속 재사용
                _audioSources[0].outputAudioMixerGroup = targetMixerGroup;
                _audioSources[0].PlayOneShot(audioCue.Clip, audioCue.Volume);
            }
            else
            {
                // 루프음이거나 BGM이면 쉬고 있는 새로운 스피커를 찾아 전용으로 할당
                AudioSource freeSource = _audioSources.Find(audio => !audio.isPlaying);
                if (freeSource != null)
                {
                    freeSource.outputAudioMixerGroup = targetMixerGroup;
                    freeSource.clip = audioCue.Clip;
                    freeSource.volume = audioCue.Volume;
                    freeSource.pitch = audioCue.Pitch;
                    freeSource.loop = true;
                    freeSource.Play();
                }
            }
        }

        private void StopAudio(AudioCueSO audioCue)
        {
            if (audioCue == null || !audioCue.IsLoop) return;

            AudioSource targetAudio = _audioSources.Find(audio => audio.clip == audioCue.Clip);
            if (targetAudio != null)
            {
                targetAudio.Stop();
                targetAudio.clip = null;
            }
        }

        private void HandleBGMChanged(float value)
        {
            // 슬라이더 값(0~1)을 오디오 믹서의 데시벨(-80~0) 단위로 변환
            float db = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;
            _bgmMixerGroup.audioMixer.SetFloat("BGMVolume", db);
        }

        private void HandleSFXChanged(float value)
        {
            float db = value > 0.0001f ? Mathf.Log10(value) * 20f : -80f;
            _sfxMixerGroup.audioMixer.SetFloat("SFXVolume", db);
        }
    }
}
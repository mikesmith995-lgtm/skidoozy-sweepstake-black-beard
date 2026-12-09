using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace Mkey
{
    public class HumanAnimationController : MonoBehaviour
    {
        private static HumanAnimationController _instance = null;

        public static HumanAnimationController Instance()
        {
            if (_instance == null)
            {
                _instance = new HumanAnimationController();
            }
            return _instance;
        }

        void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        [SerializeField]
        private AudioClip laughSound;
        [SerializeField]
        private AudioClip swordSound;

        [SerializeField]
        private AudioClip freespinSound;

        private bool isFreeSpin = false;


        private SoundMaster MSound { get { return SoundMaster.Instance; } }

        private Animator animator;

        // Start is called before the first frame update
        void Start()
        {
            animator = GetComponent<Animator>();

            // int rand = UnityEngine.Random.Range(0, 100);
            // PlayHumanAnimation(rand % 2);
            // PlayHumanAnimation(1);
            isFreeSpin = false;
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void EndAnimation(int mode)
        {
            animator.SetInteger("status", mode);
        }

        public void PlayHumanAnim()
        {
            animator.SetInteger("status", 1);
        }

        public void PlayHumanAnimation(int mode)
        {
            Debug.LogWarning("play human animation = " + mode);

            animator.SetInteger("status", mode);

            if (!isFreeSpin && mode == 1) MSound.PlayClip(0, swordSound);
            if (!isFreeSpin && mode == 2) MSound.PlayClip(0, laughSound);

            if (mode == 3)
            {
                MSound.PlayClip(0, true, freespinSound);
                isFreeSpin = true;
            }
            if (mode == 4)
            {
                MSound.StopClips(freespinSound);
                isFreeSpin = false;
            }


        }
    }
}
using UnityEngine;

namespace VeritasMortis.Investigation.Suspects
{
    /// <summary>
    /// Reusable Unity ScriptableObject storing an individual suspect or witness dossier profile.
    /// Enables designer authoring, clean inspector editing, and asset-driven suspect rosters per case.
    /// </summary>
    [CreateAssetMenu(fileName = "SO_Suspect_New", menuName = "Veritas Mortis/Investigation/Suspect Profile")]
    public sealed class SuspectProfileAsset : ScriptableObject
    {
        [SerializeField] private SuspectProfileData profile = new SuspectProfileData();

        public SuspectProfileData Profile => profile;

        public void SetProfile(SuspectProfileData data)
        {
            profile = data ?? new SuspectProfileData();
        }
    }
}

using com.koyok.democratia.Data.DataSource.Remote;
using com.koyok.democratia.Domain.Models;
using System.Text.Json;

namespace com.koyok.democratia.Data.Mapper.RemoteToDomain
{
    public interface IRemoteToDomain
    {
        public IModel Mapping(string source);
    }

    public class InternauteRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.InternauteRemoteSource)!;
            var internaute = new Internaute(
                remoteSource.id_internaute,
                remoteSource.nom_internaute,
                remoteSource.prenom_internaute,
                remoteSource.adresse_postale,
                remoteSource.courriel,
                remoteSource.hashageMDP
            );
            return internaute;
        }
    }

    public class PropositionRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.PropositionRemoteSource)!;
            var proposition = new Proposition(
                remoteSource.id_proposition,
                remoteSource.titre_proposition,
                remoteSource.description_proposition,
                remoteSource.date_publication,
                remoteSource.budget,
                remoteSource.nb_signalement,
                remoteSource.id_thematique,
                remoteSource.id_groupe
            );
            return proposition;
        }
    }

    public class ThematiqueRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.ThematiqueRemoteSource)!;
            var thematique = new Thematique(
                remoteSource.id_thematique,
                remoteSource.nom_thematique,
                remoteSource.budget_thematique,
                remoteSource.budget
            );
            return thematique;
        }
    }

    public class GroupeRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.GroupeRemoteSource)!;
            var groupe = new Groupe(
                remoteSource.id_groupe,
                remoteSource.nom_groupe,
                remoteSource.couleur_groupe,
                remoteSource.image,
                remoteSource.budget,
                remoteSource.nbj_dft_vote,
                remoteSource.nbj_dft_discuss,
                remoteSource.nb_signalement,
                remoteSource.is_admin,
                remoteSource.image_size
            );
            return groupe;
        }
    }

    public class CommentaireRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.CommentaireRemoteSource);
            var commentaire = new Commentaire(
                remoteSource!.id_commentaire,
                remoteSource.contenu_message,
                remoteSource.horodatage,
                remoteSource.nb_signalement,
                remoteSource.nom_internaute,
                remoteSource.prenom_internaute,
                (Role)remoteSource.id_role,
                remoteSource.id_internaute
            );
            return commentaire;
        }
    }

    public class DeviceInstallationRemoteToDomain : IRemoteToDomain
    {
        public IModel Mapping(string source)
        {
            var remoteSource = JsonSerializer.Deserialize(source, RemoteSourceJsonContext.Default.DeviceInstallationRemoteSource);
            var deviceInstallation = new DeviceInstallation
            {
                InstallationId = remoteSource!.InstallationId,
                Platform = remoteSource.Platform,
                PushChannel = remoteSource.PushChannel,
                Tags = remoteSource.Tags
            };
            return deviceInstallation;
        }
    }
}

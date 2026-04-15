<?php

namespace Database\Seeders;

use App\Models\Entite;
use App\Models\Notification;
use App\Models\Permission;
use App\Models\PredefinedShortcut;
use App\Models\Role;
use App\Models\SocieteContact;
use App\Models\User;
use App\Models\UserShortcut;
use Hash;
// use Illuminate\Database\Console\Seeds\WithoutModelEvents;
use Illuminate\Database\Seeder;
use Mail;

class DatabaseSeeder extends Seeder
{
    /**
     * Seed the application's database.
     */
    public function run(): void
    {
        $permissions = [
            'gerer_les_utilisateurs' => 'Consulter, Créer, Modifier Et Désactiver Des Utilisateurs',
            'gerer_les_permissions' => 'Consulter, Créer, Modifier Et Supprimer Les Permissions Des Postes',
            'gerer_les_postes' => 'Consulter, Créer, Modifier Et Désactiver Les Postes',
            'voir_historique' => 'Consulter L\'historique Des Modifications Des Données',
            'gerer_les_societes' => 'Créer, Modifier Et Désactiver Les Sociétés',
            'voir_les_societes' => 'Consulter Les Sociétés',
            'gerer_les_contacts' => 'Consulter, Créer, Modifier Et Désactiver Les Contacts',
            'voir_les_matieres' => 'Consulter Les Matières',
            'gerer_les_matieres' => 'Créer, Modifier Et Désactiver Les Matières',
            'voir_les_ddp_et_cde' => 'Consulter Les Demandes De Prix Et Les Commandes',
            'gerer_les_ddp_et_cde' => 'Créer, Modifier Et Désactiver Les Demandes De Prix Et Les Commandes',
            'gerer_mail_templates' => 'Modifier Les Modèles De Mail',
            'gerer_info_entreprise' => 'Modifier Les Informations De L\'entreprise',
            'voir_les_affaires' => 'Consulter Les Affaires',
            'gerer_les_affaires' => 'Créer, Modifier Et Désactiver Les Affaires',
            'voir_la_production' => 'Consulter La Production',
            'voir_les_reparations' => 'Consulter Les Réparations',
            'gerer_les_reparations' => 'Créer, Modifier Et Désactiver Les Réparations',
            'gerer_les_donnees_de_reference' => 'Gérer Les Données De Référence',
            'gerer_les_medias' => 'Gérer Les Médias',
            'gerer_le_materiel' => 'Gérer et Voir Le Matériel',
        ];
        foreach ($permissions as $permission => $description) {
            Permission::updateOrCreate(
                ['name' => $permission],
                ['description' => $description]
            );
        }
        Permission::whereNotIn('name', array_keys($permissions))->delete();
        // User::factory(10)->create();
        $this->call(EntiteSeeder::class);

        $Gerant = Role::factory()->create([
            'name' => 'Gérant',
            'entite_id' => 1,
            'undeletable' => true,
        ]);
        $Gerant->permissions()->sync(Permission::all());

        Role::factory()->create([
            'name' => 'Responsable Ressources Humaines',
            'entite_id' => 1,
        ]);

        Role::factory()->create([
            'name' => 'Secrétaire',
            'entite_id' => 1,
        ]);
        Role::factory()->create([
            'name' => 'Magasinier',
            'entite_id' => 1,
        ]);
        Role::factory()->create([
            'name' => 'Chef d\'équipe',
            'entite_id' => 2,
        ]);
        Role::factory()->create([
            'name' => 'Assistant Technique',
            'entite_id' => 3,
        ]);
        Role::factory()->create([
            'name' => 'Assistante chargée d\'affaires',
            'entite_id' => 1,
        ]);
        User::factory()->create([
            'last_name' => 'Admin',
            'first_name' => 'Admin',
            'phone' => '0600000000',
            'email' => 'admin@atlantismontaza.fr',
            'password' => Hash::make('password'),
            'role_id' => 1,
            'updated_at' => now(),
            'created_at' => now(),
        ]);

        // Création de 10 utilisateurs aléatoires avec des rôles aléatoires
        User::factory(10)->make()->each(function ($user) {
            $user->role_id = Role::inRandomOrder()->first()->id;
            $user->save();
        });

        Notification::factory()->times(100)->create();
        $this->call(PaysSeeder::class);
        $this->call(FormeJuridiqueSeeder::class);
        $this->call(CodeApeSeeder::class);
        $this->call(SocieteTypeSeeder::class);
        $this->call(ConditionPaiementSeeder::class);
        SocieteContact::factory()->times(100)->create();
        $this->call(PredefinedShortcutsSeeder::class);
        foreach (PredefinedShortcut::all() as $shortcut) {
            UserShortcut::create([
                'user_id' => 1,
                'shortcut_id' => $shortcut->id,
            ]);
        }
        $this->call(UniteSeeder::class);
        $this->call(FamilleSeeder::class);
        $this->call(SousFamilleSeeder::class);
        $this->call(StandardSeeder::class);
        $this->call(MaterialSeeder::class);
        $this->call(MatiereSeeder::class);
        $this->call(DdpCdeStatutSeeder::class);
        $this->call(DdpSeeder::class);
        $this->call(MailTemplateSeeder::class);
        $this->call(TypeExpeditionSeeder::class);
        $this->call(CdeSeeder::class);
    }
}

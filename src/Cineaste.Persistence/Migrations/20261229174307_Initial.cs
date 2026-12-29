using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Cineaste.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229174307_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "data_protection_keys",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                friendly_name = table.Column<string>(type: "text", nullable: true),
                xml = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_data_protection_keys", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "lists",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_lists", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalized_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                concurrency_stamp = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_roles", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "saved_imdb_ratings",
            columns: table => new
            {
                id = table.Column<string>(type: "text", nullable: false),
                rating = table.Column<decimal>(type: "numeric", nullable: true),
                vote_count = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_saved_imdb_ratings", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "list_configurations",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                culture = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                default_season_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                default_season_original_title = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                first_sort_order = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                second_sort_order = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: false),
                sort_direction = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_list_configurations", x => x.id);
                table.ForeignKey(
                    name: "fk_list_configurations_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "movie_kinds",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                watched_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                not_watched_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                not_released_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_movie_kinds", x => x.id);
                table.CheckConstraint("ch_movie_kinds_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_movie_kinds_not_released_color_valid", "not_released_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_movie_kinds_not_watched_color_valid", "not_watched_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_movie_kinds_watched_color_valid", "watched_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.ForeignKey(
                    name: "fk_movie_kinds_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "series_kinds",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                watched_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                not_watched_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                not_released_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_series_kinds", x => x.id);
                table.CheckConstraint("ch_series_kinds_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_series_kinds_not_released_color_valid", "not_released_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_series_kinds_not_watched_color_valid", "not_watched_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_series_kinds_watched_color_valid", "watched_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.ForeignKey(
                    name: "fk_series_kinds_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tags",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: false),
                is_applicable_to_movies = table.Column<bool>(type: "boolean", nullable: false),
                is_applicable_to_series = table.Column<bool>(type: "boolean", nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tags", x => x.id);
                table.CheckConstraint("ch_tags_color_valid", "color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_tags_tag_category_not_empty", "category <> ''");
                table.CheckConstraint("ch_tags_tag_name_not_empty", "name <> ''");
                table.ForeignKey(
                    name: "fk_tags_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: false),
                user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalized_user_name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                normalized_email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                email_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                password_hash = table.Column<string>(type: "text", nullable: true),
                security_stamp = table.Column<string>(type: "text", nullable: true),
                concurrency_stamp = table.Column<string>(type: "text", nullable: true),
                phone_number = table.Column<string>(type: "text", nullable: true),
                phone_number_confirmed = table.Column<bool>(type: "boolean", nullable: false),
                two_factor_enabled = table.Column<bool>(type: "boolean", nullable: false),
                lockout_end = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                lockout_enabled = table.Column<bool>(type: "boolean", nullable: false),
                access_failed_count = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_users", x => x.id);
                table.ForeignKey(
                    name: "fk_users_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "role_claims",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                role_id = table.Column<Guid>(type: "uuid", nullable: false),
                claim_type = table.Column<string>(type: "text", nullable: true),
                claim_value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_role_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_role_claims_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "tag_implications",
            columns: table => new
            {
                implied_tag_id = table.Column<Guid>(type: "uuid", nullable: false),
                implying_tag_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_tag_implications", x => new { x.implied_tag_id, x.implying_tag_id });
                table.ForeignKey(
                    name: "fk_tag_implications_tags_implied_tag_id",
                    column: x => x.implied_tag_id,
                    principalTable: "tags",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_tag_implications_tags_implying_tag_id",
                    column: x => x.implying_tag_id,
                    principalTable: "tags",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_claims",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                claim_type = table.Column<string>(type: "text", nullable: true),
                claim_value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_claims", x => x.id);
                table.ForeignKey(
                    name: "fk_user_claims_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_invitation_codes",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                user_id = table.Column<Guid>(type: "uuid", nullable: true),
                assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_invitation_codes", x => x.id);
                table.ForeignKey(
                    name: "fk_user_invitation_codes_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "user_logins",
            columns: table => new
            {
                login_provider = table.Column<string>(type: "text", nullable: false),
                provider_key = table.Column<string>(type: "text", nullable: false),
                provider_display_name = table.Column<string>(type: "text", nullable: true),
                user_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_logins", x => new { x.login_provider, x.provider_key });
                table.ForeignKey(
                    name: "fk_user_logins_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_roles",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                role_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_roles", x => new { x.user_id, x.role_id });
                table.ForeignKey(
                    name: "fk_user_roles_roles_role_id",
                    column: x => x.role_id,
                    principalTable: "roles",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_user_roles_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "user_tokens",
            columns: table => new
            {
                user_id = table.Column<Guid>(type: "uuid", nullable: false),
                login_provider = table.Column<string>(type: "text", nullable: false),
                name = table.Column<string>(type: "text", nullable: false),
                value = table.Column<string>(type: "text", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_user_tokens", x => new { x.user_id, x.login_provider, x.name });
                table.ForeignKey(
                    name: "fk_user_tokens_users_user_id",
                    column: x => x.user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "franchise_items",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                parent_franchise_id = table.Column<Guid>(type: "uuid", nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                display_number = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_franchise_items", x => x.id);
                table.CheckConstraint("ch_franchise_items_sequence_number_positive", "sequence_number > 0");
            });

        migrationBuilder.CreateTable(
            name: "franchises",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                show_titles = table.Column<bool>(type: "boolean", nullable: false),
                is_loosely_connected = table.Column<bool>(type: "boolean", nullable: false),
                continue_numbering = table.Column<bool>(type: "boolean", nullable: false),
                movie_kind_id = table.Column<Guid>(type: "uuid", nullable: false),
                series_kind_id = table.Column<Guid>(type: "uuid", nullable: false),
                kind_source = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                tmdb_id = table.Column<int>(type: "integer", nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                franchise_item_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_franchises", x => x.id);
                table.CheckConstraint("ch_franchises_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.ForeignKey(
                    name: "fk_franchises_franchise_items_franchise_item_id",
                    column: x => x.franchise_item_id,
                    principalTable: "franchise_items",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_franchises_movie_kinds_movie_kind_id",
                    column: x => x.movie_kind_id,
                    principalTable: "movie_kinds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_franchises_series_kinds_series_kind_id",
                    column: x => x.series_kind_id,
                    principalTable: "series_kinds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "limited_series",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                watch_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                release_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                network = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                kind_id = table.Column<Guid>(type: "uuid", nullable: false),
                imdb_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                tmdb_id = table.Column<int>(type: "integer", nullable: true),
                rotten_tomatoes_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                rotten_tomatoes_sub_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                imdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                tmdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                end_month = table.Column<int>(type: "integer", nullable: false),
                end_year = table.Column<int>(type: "integer", nullable: false),
                episode_count = table.Column<int>(type: "integer", nullable: false),
                is_single_day_release = table.Column<bool>(type: "boolean", nullable: false),
                start_month = table.Column<int>(type: "integer", nullable: false),
                start_year = table.Column<int>(type: "integer", nullable: false),
                franchise_item_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_limited_series", x => x.id);
                table.CheckConstraint("ch_limited_series_end_month_valid", "end_month >= 1 AND end_month <= 12");
                table.CheckConstraint("ch_limited_series_end_year_positive", "end_year > 0");
                table.CheckConstraint("ch_limited_series_episode_count_positive", "episode_count > 0");
                table.CheckConstraint("ch_limited_series_imdb_id_valid", "imdb_id ~ '^(?:tt\\d+)?$'");
                table.CheckConstraint("ch_limited_series_imdb_rating_valid", "imdb_rating >= 0.0 AND imdb_rating <= 10.0");
                table.CheckConstraint("ch_limited_series_network_not_empty", "network <> ''");
                table.CheckConstraint("ch_limited_series_period_valid", "make_date(start_year, start_month, 1) <= make_date(end_year, end_month, 1)");
                table.CheckConstraint("ch_limited_series_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.CheckConstraint("ch_limited_series_rotten_tomatoes_id_valid", "rotten_tomatoes_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_limited_series_rotten_tomatoes_sub_id_valid", "rotten_tomatoes_sub_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_limited_series_start_month_valid", "start_month >= 1 AND start_month <= 12");
                table.CheckConstraint("ch_limited_series_start_year_positive", "start_year > 0");
                table.CheckConstraint("ch_limited_series_tmdb_rating_valid", "tmdb_rating >= 0.0 AND tmdb_rating <= 10.0");
                table.ForeignKey(
                    name: "fk_limited_series_franchise_items_franchise_item_id",
                    column: x => x.franchise_item_id,
                    principalTable: "franchise_items",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_limited_series_series_kinds_kind_id",
                    column: x => x.kind_id,
                    principalTable: "series_kinds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "movies",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                is_watched = table.Column<bool>(type: "boolean", nullable: false),
                is_released = table.Column<bool>(type: "boolean", nullable: false),
                kind_id = table.Column<Guid>(type: "uuid", nullable: false),
                imdb_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                tmdb_id = table.Column<int>(type: "integer", nullable: true),
                rotten_tomatoes_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                imdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                tmdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                franchise_item_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_movies", x => x.id);
                table.CheckConstraint("ch_movies_imdb_id_valid", "imdb_id ~ '^(?:tt\\d+)?$'");
                table.CheckConstraint("ch_movies_imdb_rating_valid", "imdb_rating >= 0.0 AND imdb_rating <= 10.0");
                table.CheckConstraint("ch_movies_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.CheckConstraint("ch_movies_rotten_tomatoes_id_valid", "rotten_tomatoes_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_movies_tmdb_rating_valid", "tmdb_rating >= 0.0 AND tmdb_rating <= 10.0");
                table.CheckConstraint("ch_movies_year_positive", "year > 0");
                table.ForeignKey(
                    name: "fk_movies_franchise_items_franchise_item_id",
                    column: x => x.franchise_item_id,
                    principalTable: "franchise_items",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_movies_movie_kinds_kind_id",
                    column: x => x.kind_id,
                    principalTable: "movie_kinds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "regular_series",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                watch_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                release_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                kind_id = table.Column<Guid>(type: "uuid", nullable: false),
                imdb_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                tmdb_id = table.Column<int>(type: "integer", nullable: true),
                rotten_tomatoes_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                imdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                tmdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                franchise_item_id = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_regular_series", x => x.id);
                table.CheckConstraint("ch_regular_series_imdb_id_valid", "imdb_id ~ '^(?:tt\\d+)?$'");
                table.CheckConstraint("ch_regular_series_imdb_rating_valid", "imdb_rating >= 0.0 AND imdb_rating <= 10.0");
                table.CheckConstraint("ch_regular_series_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.CheckConstraint("ch_regular_series_rotten_tomatoes_id_valid", "rotten_tomatoes_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_regular_series_tmdb_rating_valid", "tmdb_rating >= 0.0 AND tmdb_rating <= 10.0");
                table.ForeignKey(
                    name: "fk_regular_series_franchise_items_franchise_item_id",
                    column: x => x.franchise_item_id,
                    principalTable: "franchise_items",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_regular_series_series_kinds_kind_id",
                    column: x => x.kind_id,
                    principalTable: "series_kinds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "franchise_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                franchise_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_franchise_posters", x => x.id);
                table.CheckConstraint("ch_franchise_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_franchise_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_franchise_posters_franchises_franchise_id",
                    column: x => x.franchise_id,
                    principalTable: "franchises",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "franchise_titles",
            columns: table => new
            {
                franchise_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_franchise_titles", x => new { x.franchise_id, x.id });
                table.CheckConstraint("ch_franchise_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_franchise_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_franchise_titles_franchises_franchise_id",
                    column: x => x.franchise_id,
                    principalTable: "franchises",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "limited_series_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                limited_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_limited_series_posters", x => x.id);
                table.CheckConstraint("ch_limited_series_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_limited_series_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_limited_series_posters_limited_series_limited_series_id",
                    column: x => x.limited_series_id,
                    principalTable: "limited_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "limited_series_tags",
            columns: table => new
            {
                limited_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                tag_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_limited_series_tags", x => new { x.limited_series_id, x.id });
                table.ForeignKey(
                    name: "fk_limited_series_tags_limited_series_limited_series_id",
                    column: x => x.limited_series_id,
                    principalTable: "limited_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_limited_series_tags_tags_tag_id",
                    column: x => x.tag_id,
                    principalTable: "tags",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "limited_series_titles",
            columns: table => new
            {
                limited_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_limited_series_titles", x => new { x.limited_series_id, x.id });
                table.CheckConstraint("ch_limited_series_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_limited_series_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_limited_series_titles_limited_series_limited_series_id",
                    column: x => x.limited_series_id,
                    principalTable: "limited_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "movie_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                movie_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_movie_posters", x => x.id);
                table.CheckConstraint("ch_movie_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_movie_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_movie_posters_movies_movie_id",
                    column: x => x.movie_id,
                    principalTable: "movies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "movie_tags",
            columns: table => new
            {
                movie_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                tag_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_movie_tags", x => new { x.movie_id, x.id });
                table.ForeignKey(
                    name: "fk_movie_tags_movies_movie_id",
                    column: x => x.movie_id,
                    principalTable: "movies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_movie_tags_tags_tag_id",
                    column: x => x.tag_id,
                    principalTable: "tags",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "movie_titles",
            columns: table => new
            {
                movie_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_movie_titles", x => new { x.movie_id, x.id });
                table.CheckConstraint("ch_movie_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_movie_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_movie_titles_movies_movie_id",
                    column: x => x.movie_id,
                    principalTable: "movies",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "list_items",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                list_id = table.Column<Guid>(type: "uuid", nullable: false),
                movie_id = table.Column<Guid>(type: "uuid", nullable: true),
                series_id = table.Column<Guid>(type: "uuid", nullable: true),
                limited_series_id = table.Column<Guid>(type: "uuid", nullable: true),
                franchise_id = table.Column<Guid>(type: "uuid", nullable: true),
                normalized_title = table.Column<string>(type: "text", nullable: false),
                normalized_original_title = table.Column<string>(type: "text", nullable: false),
                normalized_short_title = table.Column<string>(type: "text", nullable: false),
                normalized_short_original_title = table.Column<string>(type: "text", nullable: false),
                start_year = table.Column<int>(type: "integer", nullable: true),
                end_year = table.Column<int>(type: "integer", nullable: true),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                active_color = table.Column<string>(type: "character(7)", fixedLength: true, maxLength: 7, nullable: true),
                is_standalone = table.Column<bool>(type: "boolean", nullable: false),
                is_shown = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_list_items", x => x.id);
                table.CheckConstraint("ch_list_items_active_color_valid", "active_color ~ '^#[0-9A-Fa-f]{6}$'");
                table.CheckConstraint("ch_list_items_sequence_number_non_negative", "sequence_number >= 0");
                table.ForeignKey(
                    name: "fk_list_items_franchises_franchise_id",
                    column: x => x.franchise_id,
                    principalTable: "franchises",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_list_items_limited_series_limited_series_id",
                    column: x => x.limited_series_id,
                    principalTable: "limited_series",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_list_items_lists_list_id",
                    column: x => x.list_id,
                    principalTable: "lists",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_list_items_movies_movie_id",
                    column: x => x.movie_id,
                    principalTable: "movies",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "fk_list_items_regular_series_series_id",
                    column: x => x.series_id,
                    principalTable: "regular_series",
                    principalColumn: "id");
            });

        migrationBuilder.CreateTable(
            name: "regular_series_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                regular_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_regular_series_posters", x => x.id);
                table.CheckConstraint("ch_regular_series_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_regular_series_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_regular_series_posters_regular_series_regular_series_id",
                    column: x => x.regular_series_id,
                    principalTable: "regular_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "regular_series_tags",
            columns: table => new
            {
                regular_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                tag_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_regular_series_tags", x => new { x.regular_series_id, x.id });
                table.ForeignKey(
                    name: "fk_regular_series_tags_regular_series_regular_series_id",
                    column: x => x.regular_series_id,
                    principalTable: "regular_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_regular_series_tags_tags_tag_id",
                    column: x => x.tag_id,
                    principalTable: "tags",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "regular_series_titles",
            columns: table => new
            {
                regular_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_regular_series_titles", x => new { x.regular_series_id, x.id });
                table.CheckConstraint("ch_regular_series_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_regular_series_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_regular_series_titles_regular_series_regular_series_id",
                    column: x => x.regular_series_id,
                    principalTable: "regular_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "seasons",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                watch_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                release_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                network = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                tmdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                regular_series_id = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_seasons", x => x.id);
                table.CheckConstraint("ch_seasons_network_not_empty", "network <> ''");
                table.CheckConstraint("ch_seasons_sequence_number_positive", "sequence_number > 0");
                table.CheckConstraint("ch_seasons_tmdb_rating_valid", "tmdb_rating >= 0.0 AND tmdb_rating <= 10.0");
                table.ForeignKey(
                    name: "fk_seasons_regular_series_regular_series_id",
                    column: x => x.regular_series_id,
                    principalTable: "regular_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "special_episodes",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                month = table.Column<int>(type: "integer", nullable: false),
                year = table.Column<int>(type: "integer", nullable: false),
                is_watched = table.Column<bool>(type: "boolean", nullable: false),
                is_released = table.Column<bool>(type: "boolean", nullable: false),
                network = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                rotten_tomatoes_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                tmdb_rating = table.Column<decimal>(type: "numeric", nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                regular_series_id = table.Column<Guid>(type: "uuid", nullable: false),
                tmdb_episode_number = table.Column<int>(type: "integer", nullable: true),
                tmdb_season_number = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_special_episodes", x => x.id);
                table.CheckConstraint("ch_special_episodes_month_valid", "month >= 1 AND month <= 12");
                table.CheckConstraint("ch_special_episodes_network_not_empty", "network <> ''");
                table.CheckConstraint("ch_special_episodes_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.CheckConstraint("ch_special_episodes_rotten_tomatoes_id_valid", "rotten_tomatoes_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_special_episodes_sequence_number_positive", "sequence_number > 0");
                table.CheckConstraint("ch_special_episodes_tmdb_episode_number", "tmdb_episode_number > 0");
                table.CheckConstraint("ch_special_episodes_tmdb_rating_valid", "tmdb_rating >= 0.0 AND tmdb_rating <= 10.0");
                table.CheckConstraint("ch_special_episodes_tmdb_season_number", "tmdb_season_number >= 0");
                table.CheckConstraint("ch_special_episodes_year_positive", "year > 0");
                table.ForeignKey(
                    name: "fk_special_episodes_regular_series_regular_series_id",
                    column: x => x.regular_series_id,
                    principalTable: "regular_series",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "season_parts",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                rotten_tomatoes_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                poster_hash = table.Column<string>(type: "character(64)", fixedLength: true, maxLength: 64, nullable: true),
                season_id = table.Column<Guid>(type: "uuid", nullable: false),
                end_month = table.Column<int>(type: "integer", nullable: false),
                end_year = table.Column<int>(type: "integer", nullable: false),
                episode_count = table.Column<int>(type: "integer", nullable: false),
                is_single_day_release = table.Column<bool>(type: "boolean", nullable: false),
                start_month = table.Column<int>(type: "integer", nullable: false),
                start_year = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_season_parts", x => x.id);
                table.CheckConstraint("ch_season_parts_end_month_valid", "end_month >= 1 AND end_month <= 12");
                table.CheckConstraint("ch_season_parts_end_year_positive", "end_year > 0");
                table.CheckConstraint("ch_season_parts_episode_count_positive", "episode_count > 0");
                table.CheckConstraint("ch_season_parts_period_valid", "make_date(start_year, start_month, 1) <= make_date(end_year, end_month, 1)");
                table.CheckConstraint("ch_season_parts_poster_hash_valid", "poster_hash ~ '^[0-9a-fA-F]{64}$'");
                table.CheckConstraint("ch_season_parts_rotten_tomatoes_id_valid", "rotten_tomatoes_id ~ '^((?:m|tv)/[^\\s]+)?$'");
                table.CheckConstraint("ch_season_parts_start_month_valid", "start_month >= 1 AND start_month <= 12");
                table.CheckConstraint("ch_season_parts_start_year_positive", "start_year > 0");
                table.ForeignKey(
                    name: "fk_season_parts_seasons_season_id",
                    column: x => x.season_id,
                    principalTable: "seasons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "season_titles",
            columns: table => new
            {
                season_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_season_titles", x => new { x.season_id, x.id });
                table.CheckConstraint("ch_season_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_season_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_season_titles_seasons_season_id",
                    column: x => x.season_id,
                    principalTable: "seasons",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "special_episode_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                special_episode_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_special_episode_posters", x => x.id);
                table.CheckConstraint("ch_special_episode_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_special_episode_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_special_episode_posters_special_episodes_special_episode_id",
                    column: x => x.special_episode_id,
                    principalTable: "special_episodes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "special_episode_titles",
            columns: table => new
            {
                special_episode_id = table.Column<Guid>(type: "uuid", nullable: false),
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                sequence_number = table.Column<int>(type: "integer", nullable: false),
                is_original = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_special_episode_titles", x => new { x.special_episode_id, x.id });
                table.CheckConstraint("ch_special_episode_titles_name_not_empty", "name <> ''");
                table.CheckConstraint("ch_special_episode_titles_sequence_number_positive", "sequence_number > 0");
                table.ForeignKey(
                    name: "fk_special_episode_titles_special_episodes_special_episode_id",
                    column: x => x.special_episode_id,
                    principalTable: "special_episodes",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "season_posters",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                season_part_id = table.Column<Guid>(type: "uuid", nullable: false),
                data = table.Column<byte[]>(type: "bytea", nullable: false),
                content_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_season_posters", x => x.id);
                table.CheckConstraint("ch_season_posters_content_type_not_empty", "content_type <> ''");
                table.CheckConstraint("ch_season_posters_data_not_empty", "length(data) > 0");
                table.ForeignKey(
                    name: "fk_season_posters_season_parts_season_part_id",
                    column: x => x.season_part_id,
                    principalTable: "season_parts",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "ix_franchise_items_parent_franchise_id",
            table: "franchise_items",
            column: "parent_franchise_id");

        migrationBuilder.CreateIndex(
            name: "ix_franchise_posters_franchise_id",
            table: "franchise_posters",
            column: "franchise_id");

        migrationBuilder.CreateIndex(
            name: "ix_franchises_franchise_item_id",
            table: "franchises",
            column: "franchise_item_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_franchises_movie_kind_id",
            table: "franchises",
            column: "movie_kind_id");

        migrationBuilder.CreateIndex(
            name: "ix_franchises_series_kind_id",
            table: "franchises",
            column: "series_kind_id");

        migrationBuilder.CreateIndex(
            name: "ix_limited_series_franchise_item_id",
            table: "limited_series",
            column: "franchise_item_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_limited_series_kind_id",
            table: "limited_series",
            column: "kind_id");

        migrationBuilder.CreateIndex(
            name: "ix_limited_series_posters_limited_series_id",
            table: "limited_series_posters",
            column: "limited_series_id");

        migrationBuilder.CreateIndex(
            name: "ix_limited_series_tags_tag_id",
            table: "limited_series_tags",
            column: "tag_id");

        migrationBuilder.CreateIndex(
            name: "ix_list_configurations_list_id",
            table: "list_configurations",
            column: "list_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_list_items_franchise_id",
            table: "list_items",
            column: "franchise_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_list_items_limited_series_id",
            table: "list_items",
            column: "limited_series_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_list_items_list_id",
            table: "list_items",
            column: "list_id");

        migrationBuilder.CreateIndex(
            name: "ix_list_items_movie_id",
            table: "list_items",
            column: "movie_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_list_items_sequence_number",
            table: "list_items",
            column: "sequence_number");

        migrationBuilder.CreateIndex(
            name: "ix_list_items_series_id",
            table: "list_items",
            column: "series_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_movie_kinds_list_id",
            table: "movie_kinds",
            column: "list_id");

        migrationBuilder.CreateIndex(
            name: "ix_movie_kinds_name_list_id",
            table: "movie_kinds",
            columns: new[] { "name", "list_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_movie_posters_movie_id",
            table: "movie_posters",
            column: "movie_id");

        migrationBuilder.CreateIndex(
            name: "ix_movie_tags_tag_id",
            table: "movie_tags",
            column: "tag_id");

        migrationBuilder.CreateIndex(
            name: "ix_movies_franchise_item_id",
            table: "movies",
            column: "franchise_item_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_movies_kind_id",
            table: "movies",
            column: "kind_id");

        migrationBuilder.CreateIndex(
            name: "ix_regular_series_franchise_item_id",
            table: "regular_series",
            column: "franchise_item_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_regular_series_kind_id",
            table: "regular_series",
            column: "kind_id");

        migrationBuilder.CreateIndex(
            name: "ix_regular_series_posters_regular_series_id",
            table: "regular_series_posters",
            column: "regular_series_id");

        migrationBuilder.CreateIndex(
            name: "ix_regular_series_tags_tag_id",
            table: "regular_series_tags",
            column: "tag_id");

        migrationBuilder.CreateIndex(
            name: "ix_role_claims_role_id",
            table: "role_claims",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "roles",
            column: "normalized_name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_season_parts_season_id",
            table: "season_parts",
            column: "season_id");

        migrationBuilder.CreateIndex(
            name: "ix_season_posters_season_part_id",
            table: "season_posters",
            column: "season_part_id");

        migrationBuilder.CreateIndex(
            name: "ix_seasons_regular_series_id",
            table: "seasons",
            column: "regular_series_id");

        migrationBuilder.CreateIndex(
            name: "ix_series_kinds_list_id",
            table: "series_kinds",
            column: "list_id");

        migrationBuilder.CreateIndex(
            name: "ix_series_kinds_name_list_id",
            table: "series_kinds",
            columns: new[] { "name", "list_id" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_special_episode_posters_special_episode_id",
            table: "special_episode_posters",
            column: "special_episode_id");

        migrationBuilder.CreateIndex(
            name: "ix_special_episodes_regular_series_id",
            table: "special_episodes",
            column: "regular_series_id");

        migrationBuilder.CreateIndex(
            name: "ix_tag_implications_implying_tag_id",
            table: "tag_implications",
            column: "implying_tag_id");

        migrationBuilder.CreateIndex(
            name: "ix_tags_list_id",
            table: "tags",
            column: "list_id");

        migrationBuilder.CreateIndex(
            name: "ix_tags_name_category",
            table: "tags",
            columns: new[] { "name", "category" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_user_claims_user_id",
            table: "user_claims",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_invitation_codes_user_id",
            table: "user_invitation_codes",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_logins_user_id",
            table: "user_logins",
            column: "user_id");

        migrationBuilder.CreateIndex(
            name: "ix_user_roles_role_id",
            table: "user_roles",
            column: "role_id");

        migrationBuilder.CreateIndex(
            name: "ix_users_list_id",
            table: "users",
            column: "list_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_users_normalized_email",
            table: "users",
            column: "normalized_email");

        migrationBuilder.CreateIndex(
            name: "ix_users_normalized_user_name",
            table: "users",
            column: "normalized_user_name",
            unique: true);

        migrationBuilder.AddForeignKey(
            name: "fk_franchise_items_franchises_parent_franchise_id",
            table: "franchise_items",
            column: "parent_franchise_id",
            principalTable: "franchises",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_franchise_items_franchises_parent_franchise_id",
            table: "franchise_items");

        migrationBuilder.DropTable(
            name: "data_protection_keys");

        migrationBuilder.DropTable(
            name: "franchise_posters");

        migrationBuilder.DropTable(
            name: "franchise_titles");

        migrationBuilder.DropTable(
            name: "limited_series_posters");

        migrationBuilder.DropTable(
            name: "limited_series_tags");

        migrationBuilder.DropTable(
            name: "limited_series_titles");

        migrationBuilder.DropTable(
            name: "list_configurations");

        migrationBuilder.DropTable(
            name: "list_items");

        migrationBuilder.DropTable(
            name: "movie_posters");

        migrationBuilder.DropTable(
            name: "movie_tags");

        migrationBuilder.DropTable(
            name: "movie_titles");

        migrationBuilder.DropTable(
            name: "regular_series_posters");

        migrationBuilder.DropTable(
            name: "regular_series_tags");

        migrationBuilder.DropTable(
            name: "regular_series_titles");

        migrationBuilder.DropTable(
            name: "role_claims");

        migrationBuilder.DropTable(
            name: "saved_imdb_ratings");

        migrationBuilder.DropTable(
            name: "season_posters");

        migrationBuilder.DropTable(
            name: "season_titles");

        migrationBuilder.DropTable(
            name: "special_episode_posters");

        migrationBuilder.DropTable(
            name: "special_episode_titles");

        migrationBuilder.DropTable(
            name: "tag_implications");

        migrationBuilder.DropTable(
            name: "user_claims");

        migrationBuilder.DropTable(
            name: "user_invitation_codes");

        migrationBuilder.DropTable(
            name: "user_logins");

        migrationBuilder.DropTable(
            name: "user_roles");

        migrationBuilder.DropTable(
            name: "user_tokens");

        migrationBuilder.DropTable(
            name: "limited_series");

        migrationBuilder.DropTable(
            name: "movies");

        migrationBuilder.DropTable(
            name: "season_parts");

        migrationBuilder.DropTable(
            name: "special_episodes");

        migrationBuilder.DropTable(
            name: "tags");

        migrationBuilder.DropTable(
            name: "roles");

        migrationBuilder.DropTable(
            name: "users");

        migrationBuilder.DropTable(
            name: "seasons");

        migrationBuilder.DropTable(
            name: "regular_series");

        migrationBuilder.DropTable(
            name: "franchises");

        migrationBuilder.DropTable(
            name: "franchise_items");

        migrationBuilder.DropTable(
            name: "movie_kinds");

        migrationBuilder.DropTable(
            name: "series_kinds");

        migrationBuilder.DropTable(
            name: "lists");
    }
}

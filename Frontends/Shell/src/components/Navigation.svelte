<script lang="ts">
    import { Link } from "svelte-routing";
    import { authStore } from "../stores/auth";
    import styles from "./Navigation.module.css";

    function handleLogin() {
        authStore.login();
    }

    function handleLogout() {
        authStore.logout();
    }
</script>

<nav class={styles.nav}>
    <div class={styles.container}>
        <div class={styles.brand}>
            <Link to="/">DDD Architecture</Link>
        </div>

        <div class={styles.links}>
            <Link to="/">Home</Link>
            <Link to="/orders">Orders</Link>
        </div>

        <div class={styles.auth}>
            {#if $authStore.isAuthenticated}
                <span class={styles.username}
                    >{$authStore.user?.profile?.name || "User"}</span
                >
                <wa-button
                    on:click={handleLogout}
                    variant="outline"
                    size="small"
                >
                    Logout
                </wa-button>
            {:else}
                <wa-button
                    on:click={handleLogin}
                    variant="primary"
                    size="small"
                >
                    Login
                </wa-button>
            {/if}
        </div>
    </div>
</nav>

<script lang="ts">
    import { onMount } from "svelte";
    import styles from "./ErrorBoundary.module.css";

    export let fallbackName: string = "Component";

    let error: Error | null = null;
    let errorInfo: string | null = null;

    function handleError(event: ErrorEvent) {
        error = event.error;
        errorInfo = event.message;
        console.error("Error boundary caught:", event.error);
    }

    function reset() {
        error = null;
        errorInfo = null;
    }

    onMount(() => {
        window.addEventListener("error", handleError);
        return () => {
            window.removeEventListener("error", handleError);
        };
    });
</script>

{#if error}
    <div class={styles.errorBoundary}>
        <wa-alert variant="danger">
            <div class={styles.errorContent}>
                <h3>⚠️ {fallbackName} encountered an error</h3>
                <p class={styles.errorMessage}>{error.message}</p>
                {#if errorInfo}
                    <details class={styles.errorDetails}>
                        <summary>Error Details</summary>
                        <pre>{errorInfo}</pre>
                    </details>
                {/if}
                <wa-button on:click={reset} variant="outline" size="small">
                    Retry
                </wa-button>
            </div>
        </wa-alert>
    </div>
{:else}
    <slot />
{/if}

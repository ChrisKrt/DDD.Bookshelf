<script lang="ts">
    import styles from "./Home.module.css";
</script>

<div class={styles.home}>
    <h1>Welcome to DDD Architecture</h1>
    <p>
        This is a microfrontend application showcasing Domain-Driven Design
        principles.
    </p>

    <div class={styles.features}>
        <wa-card>
            <h2>Domain Slices</h2>
            <p>
                Each domain is a vertical slice with its own frontend, backend,
                and data access.
            </p>
        </wa-card>

        <wa-card>
            <h2>Module Federation</h2>
            <p>
                Microfrontends are loaded dynamically at runtime using Module
                Federation.
            </p>
        </wa-card>

        <wa-card>
            <h2>CQRS & DDD</h2>
            <p>
                Command Query Responsibility Segregation with Domain-Driven
                Design patterns.
            </p>
        </wa-card>
    </div>
</div>

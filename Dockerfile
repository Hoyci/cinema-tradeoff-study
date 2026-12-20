FROM postgres:16-alpine

ENV POSTGRES_DB=bilheteria
ENV POSTGRES_USER=postgres
ENV POSTGRES_PASSWORD=postgres

EXPOSE 5432

VOLUME /var/lib/postgresql/data

HEALTHCHECK --interval=10s --timeout=5s --retries=5 CMD pg_isready -U postgres -d bilheteria

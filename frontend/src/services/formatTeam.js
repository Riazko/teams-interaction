export const processLoadedThematicGroups = function (thematicGroups) {
    return thematicGroups.map(tg => {
        return {
            ...tg,
            curator: tg.curator !== null ? {
                ...tg.curator,
            } : null,
            students: tg.students.map(student => {
                return {
                    ...student,
                };
            }),
        };
    });
};

export const getTeam = function (thematicGroups) {
    const users = [];

    for (const tg of thematicGroups) {

        if (tg.curator) {
            users.push({
                id: tg.curator.userId,
                fullname: tg.curator.fullname,
                photo: tg.curator.photo,
                role: (1 < thematicGroups.length) && tg.isMain ? 'Главный куратор проекта' : 'Куратор проекта',
            });
        }

        for (const student of tg.students) {
            users.push({
                id: student.userId,
                fullname: student.fullname,
                photo: student.photo,
                role: null,
            });
        }
    }

    return users;
};